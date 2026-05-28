using LowPolyGame.Core;
using LowPolyGame.Core.Events;
using UnityEngine;
using UnityEngine.UI;

namespace LowPolyGame.UI
{
    public sealed class MainMenuUI : MonoBehaviour
    {
        private const string GameSceneName = "GameScene";

        [SerializeField] private VoidEventChannel playClickedChannel;
        [SerializeField] private VoidEventChannel quitClickedChannel;
        [SerializeField] private Button playButton;
        [SerializeField] private Button quitButton;

        private void OnEnable()
        {
            if (playClickedChannel != null)
            {
                playClickedChannel.OnEventRaised += HandlePlayClicked;
            }

            if (quitClickedChannel != null)
            {
                quitClickedChannel.OnEventRaised += HandleQuitClicked;
            }

            if (playButton != null)
            {
                playButton.onClick.AddListener(RaisePlayClicked);
            }

            if (quitButton != null)
            {
                quitButton.onClick.AddListener(RaiseQuitClicked);
            }
        }

        private void OnDisable()
        {
            if (playClickedChannel != null)
            {
                playClickedChannel.OnEventRaised -= HandlePlayClicked;
            }

            if (quitClickedChannel != null)
            {
                quitClickedChannel.OnEventRaised -= HandleQuitClicked;
            }

            if (playButton != null)
            {
                playButton.onClick.RemoveListener(RaisePlayClicked);
            }

            if (quitButton != null)
            {
                quitButton.onClick.RemoveListener(RaiseQuitClicked);
            }
        }

        private void RaisePlayClicked()
        {
            playClickedChannel?.RaiseEvent();
        }

        private void RaiseQuitClicked()
        {
            quitClickedChannel?.RaiseEvent();
        }

        private void HandlePlayClicked()
        {
            SceneLoader.LoadScene(GameSceneName);
        }

        private void HandleQuitClicked()
        {
            Application.Quit();
        }
    }
}
