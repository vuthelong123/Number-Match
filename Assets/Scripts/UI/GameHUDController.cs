using System;
using TMPro;
using UnityEngine;

namespace NumberMatch.UI
{
    public class GameHUDController : MonoBehaviour
    {
        [Header("Gameplay HUD")]
        [SerializeField] private GameObject gameplayHudRoot;
        [SerializeField] private TMP_Text levelTitleText;
        [SerializeField] private TMP_Text remainingBlocksText;
        [SerializeField] private UnityEngine.UI.Button replayButton;

        [Header("Start Menu Panel")]
        [SerializeField] private GameObject startMenuPanel;
        [SerializeField] private TMP_Text startSubtitleText;
        [SerializeField] private UnityEngine.UI.Button startPlayButton;
        [SerializeField] private UnityEngine.UI.Button startExitButton;

        [Header("Win Panel")]
        [SerializeField] private GameObject winPanel;
        [SerializeField] private TMP_Text winTitleText;
        [SerializeField] private TMP_Text winSubtitleText;
        [SerializeField] private TMP_Text winNextButtonText;
        [SerializeField] private UnityEngine.UI.Button winNextButton;
        [SerializeField] private UnityEngine.UI.Button winReplayButton;

        [Header("Lose Panel")]
        [SerializeField] private GameObject losePanel;
        [SerializeField] private TMP_Text loseReasonText;
        [SerializeField] private UnityEngine.UI.Button loseReplayButton;
        [SerializeField] private UnityEngine.UI.Button loseExitButton;

        public event Action OnPlayClicked;
        public event Action OnExitGameClicked;
        public event Action OnReplayClicked;
        public event Action OnNextLevelClicked;
        public event Action OnLoseExitClicked;

        public void ConfigureReferences(
            GameObject hudRoot,
            TMP_Text levelTitle,
            TMP_Text remainingText,
            UnityEngine.UI.Button replayBtn,
            GameObject startMenuRoot,
            TMP_Text startSubText,
            UnityEngine.UI.Button playBtn,
            UnityEngine.UI.Button startExitBtn,
            GameObject winRoot,
            TMP_Text winTitle,
            TMP_Text winSub,
            TMP_Text winNextTxt,
            UnityEngine.UI.Button winNextBtn,
            UnityEngine.UI.Button winReplayBtn,
            GameObject loseRoot,
            TMP_Text loseReason,
            UnityEngine.UI.Button loseReplayBtn,
            UnityEngine.UI.Button loseExitBtn)
        {
            gameplayHudRoot = hudRoot;
            levelTitleText = levelTitle;
            remainingBlocksText = remainingText;
            replayButton = replayBtn;

            startMenuPanel = startMenuRoot;
            startSubtitleText = startSubText;
            startPlayButton = playBtn;
            startExitButton = startExitBtn;

            winPanel = winRoot;
            winTitleText = winTitle;
            winSubtitleText = winSub;
            winNextButtonText = winNextTxt;
            winNextButton = winNextBtn;
            winReplayButton = winReplayBtn;

            losePanel = loseRoot;
            loseReasonText = loseReason;
            loseReplayButton = loseReplayBtn;
            loseExitButton = loseExitBtn;
        }

        private void Awake()
        {
            if (startPlayButton != null)
            {
                startPlayButton.onClick.AddListener(() => OnPlayClicked?.Invoke());
            }
            if (startExitButton != null)
            {
                startExitButton.onClick.AddListener(() => OnExitGameClicked?.Invoke());
            }
            if (replayButton != null)
            {
                replayButton.onClick.AddListener(() => OnReplayClicked?.Invoke());
            }
            if (winNextButton != null)
            {
                winNextButton.onClick.AddListener(() => OnNextLevelClicked?.Invoke());
            }
            if (winReplayButton != null)
            {
                winReplayButton.onClick.AddListener(() => OnReplayClicked?.Invoke());
            }
            if (loseReplayButton != null)
            {
                loseReplayButton.onClick.AddListener(() => OnReplayClicked?.Invoke());
            }
            if (loseExitButton != null)
            {
                loseExitButton.onClick.AddListener(() => OnLoseExitClicked?.Invoke());
            }
        }

        public void ShowStartMenu()
        {
            if (gameplayHudRoot != null)
            {
                gameplayHudRoot.SetActive(false);
            }
            HideResultPanels();
            if (startSubtitleText != null)
            {
                startSubtitleText.text = "Clear the path & match 3 identical numbers!";
            }
            if (startMenuPanel != null)
            {
                startMenuPanel.SetActive(true);
            }
        }

        public void HideStartMenu()
        {
            if (startMenuPanel != null)
            {
                startMenuPanel.SetActive(false);
            }
            if (gameplayHudRoot != null)
            {
                gameplayHudRoot.SetActive(true);
            }
        }

        public void ShowWebExitNotice()
        {
            if (startSubtitleText != null)
            {
                startSubtitleText.text = "Thanks for playing! You can close this browser tab.";
            }
        }

        public void UpdateLevelHeader(int levelNumber, int totalLevels, string levelName)
        {
            if (levelTitleText != null)
            {
                string subtitle = string.IsNullOrEmpty(levelName) ? string.Empty : $" - {levelName}";
                levelTitleText.text = $"LEVEL {levelNumber}/{totalLevels}{subtitle}";
            }
        }

        public void UpdateRemainingBlocks(int remainingCount)
        {
            if (remainingBlocksText != null)
            {
                remainingBlocksText.text = $"BLOCKS: {remainingCount}";
            }
        }

        public void HideResultPanels()
        {
            if (winPanel != null)
            {
                winPanel.SetActive(false);
            }
            if (losePanel != null)
            {
                losePanel.SetActive(false);
            }
        }

        public void ShowWinPanel(int clearedLevelNumber, bool isFinalLevel)
        {
            if (losePanel != null)
            {
                losePanel.SetActive(false);
            }
            if (winPanel != null)
            {
                winPanel.SetActive(true);
            }
            if (winTitleText != null)
            {
                winTitleText.text = isFinalLevel ? "ALL LEVELS CLEAR!" : "LEVEL CLEAR!";
            }
            if (winSubtitleText != null)
            {
                winSubtitleText.text = isFinalLevel
                    ? "You conquered every puzzle!"
                    : $"Level {clearedLevelNumber} complete!";
            }
            if (winNextButtonText != null)
            {
                winNextButtonText.text = isFinalLevel ? "PLAY AGAIN" : "NEXT LEVEL";
            }
        }

        public void ShowLosePanel(string reason)
        {
            if (winPanel != null)
            {
                winPanel.SetActive(false);
            }
            if (losePanel != null)
            {
                losePanel.SetActive(true);
            }
            if (loseReasonText != null)
            {
                loseReasonText.text = string.IsNullOrEmpty(reason) ? "Tray is full!" : reason;
            }
        }
    }
}
