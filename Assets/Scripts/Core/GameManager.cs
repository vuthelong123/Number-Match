using System.Collections.Generic;
using NumberMatch.Data;
using NumberMatch.Gameplay;
using NumberMatch.UI;
using UnityEngine;

namespace NumberMatch.Core
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private BoardController boardController;
        [SerializeField] private TrayController trayController;
        [SerializeField] private InputController inputController;
        [SerializeField] private GameHUDController hudController;

        private List<LevelData> levels = new List<LevelData>();
        private int currentLevelIndex;

        public GameState CurrentState { get; private set; } = GameState.Menu;
        public int CurrentLevelIndex => currentLevelIndex;
        public int TotalLevels => levels.Count;

        public void ConfigureReferences(
            BoardController board,
            TrayController tray,
            InputController input,
            GameHUDController hud)
        {
            boardController = board;
            trayController = tray;
            inputController = input;
            hudController = hud;
        }

        private void OnEnable()
        {
            if (inputController != null)
            {
                inputController.OnBlockTapped += HandleBlockTapped;
            }
            if (trayController != null)
            {
                trayController.OnTraySettled += HandleTraySettled;
                trayController.OnMatchCleared += HandleMatchCleared;
            }
            if (hudController != null)
            {
                hudController.OnPlayClicked += StartGameFromMenu;
                hudController.OnExitGameClicked += QuitGame;
                hudController.OnReplayClicked += RestartCurrentLevel;
                hudController.OnNextLevelClicked += LoadNextLevel;
                hudController.OnLoseExitClicked += ReturnToStartMenu;
            }
        }

        private void OnDisable()
        {
            if (inputController != null)
            {
                inputController.OnBlockTapped -= HandleBlockTapped;
            }
            if (trayController != null)
            {
                trayController.OnTraySettled -= HandleTraySettled;
                trayController.OnMatchCleared -= HandleMatchCleared;
            }
            if (hudController != null)
            {
                hudController.OnPlayClicked -= StartGameFromMenu;
                hudController.OnExitGameClicked -= QuitGame;
                hudController.OnReplayClicked -= RestartCurrentLevel;
                hudController.OnNextLevelClicked -= LoadNextLevel;
                hudController.OnLoseExitClicked -= ReturnToStartMenu;
            }
        }

        private void Start()
        {
            levels = LevelLoader.LoadAllLevels();
            if (levels.Count == 0)
            {
                Debug.LogError("[GameManager] No JSON level files found in Assets/Resources/Levels!");
                return;
            }

            ShowStartMenu();
        }

        public void ShowStartMenu()
        {
            CurrentState = GameState.Menu;
            if (inputController != null)
            {
                inputController.InputEnabled = false;
            }
            if (boardController != null)
            {
                boardController.ClearBoard();
                boardController.SetBoardVisualVisible(false);
            }
            if (trayController != null)
            {
                trayController.ClearAndConfigure(levels.Count > 0 ? levels[0].trayCapacity : 5);
                trayController.SetTrayVisualVisible(false);
            }
            if (hudController != null)
            {
                hudController.ShowStartMenu();
            }
        }

        public void StartGameFromMenu()
        {
            if (hudController != null)
            {
                hudController.HideStartMenu();
            }
            LoadLevel(0);
        }

        public void ReturnToStartMenu()
        {
            ShowStartMenu();
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#elif UNITY_WEBGL
            if (hudController != null)
            {
                hudController.ShowWebExitNotice();
            }
            Application.Quit();
#else
            Application.Quit();
#endif
        }

        public void LoadLevel(int index)
        {
            if (levels.Count == 0)
            {
                return;
            }

            currentLevelIndex = Mathf.Clamp(index, 0, levels.Count - 1);
            LevelData levelData = levels[currentLevelIndex];

            CurrentState = GameState.Playing;
            if (inputController != null)
            {
                inputController.InputEnabled = true;
            }

            if (trayController != null)
            {
                trayController.ClearAndConfigure(levelData.trayCapacity);
            }

            if (boardController != null)
            {
                boardController.BuildLevel(levelData);
            }

            if (hudController != null)
            {
                hudController.HideStartMenu();
                hudController.HideResultPanels();
                hudController.UpdateLevelHeader(
                    levelData.levelNumber,
                    levels.Count,
                    levelData.levelName);
                hudController.UpdateRemainingBlocks(GetTotalRemainingBlocks());
            }
        }

        public void RestartCurrentLevel()
        {
            LoadLevel(currentLevelIndex);
        }

        public void LoadNextLevel()
        {
            if (levels.Count == 0)
            {
                return;
            }

            int nextIndex = (currentLevelIndex + 1) % levels.Count;
            LoadLevel(nextIndex);
        }

        private void HandleBlockTapped(NumberBlock block)
        {
            if (CurrentState != GameState.Playing || boardController == null || trayController == null)
            {
                return;
            }

            boardController.TryInteractWithBlock(block, trayController, () =>
            {
                if (hudController != null)
                {
                    hudController.UpdateRemainingBlocks(GetTotalRemainingBlocks());
                }
            });
        }

        private void HandleMatchCleared(int matchedNumber)
        {
            if (hudController != null)
            {
                hudController.UpdateRemainingBlocks(GetTotalRemainingBlocks());
            }
        }

        private void HandleTraySettled()
        {
            if (CurrentState != GameState.Playing || boardController == null || trayController == null)
            {
                return;
            }

            if (hudController != null)
            {
                hudController.UpdateRemainingBlocks(GetTotalRemainingBlocks());
            }

            if (boardController.RemainingBoardBlocks == 0 && trayController.OccupiedCount == 0)
            {
                TriggerWin();
                return;
            }

            if (trayController.IsFull)
            {
                TriggerLose("Tray is full! Match 3 identical numbers before slots fill up.");
                return;
            }

            if (boardController.RemainingBoardBlocks > 0 && !boardController.HasAnyMovableBlock())
            {
                TriggerLose("No movable blocks left!");
            }
        }

        private int GetTotalRemainingBlocks()
        {
            int onBoard = boardController != null ? boardController.RemainingBoardBlocks : 0;
            int inTray = trayController != null ? trayController.ActiveNonMatchingCount : 0;
            return onBoard + inTray;
        }

        private void TriggerWin()
        {
            CurrentState = GameState.Won;
            if (inputController != null)
            {
                inputController.InputEnabled = false;
            }

            bool isFinalLevel = currentLevelIndex >= levels.Count - 1;
            if (hudController != null)
            {
                hudController.ShowWinPanel(levels[currentLevelIndex].levelNumber, isFinalLevel);
            }
        }

        private void TriggerLose(string reason)
        {
            CurrentState = GameState.Lost;
            if (inputController != null)
            {
                inputController.InputEnabled = false;
            }

            if (hudController != null)
            {
                hudController.ShowLosePanel(reason);
            }
        }
    }
}
