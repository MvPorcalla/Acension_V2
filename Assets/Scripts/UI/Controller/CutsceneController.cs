// Assets/Scripts/UI/Controllers/CutsceneController.cs

using UnityEngine;
using UnityEngine.UI;
using Ascension.Core;

namespace Ascension.UI.Controllers
{
    public class CutsceneController : MonoBehaviour
    {
        [SerializeField] private Button proceedButton;
        [SerializeField] private string cutsceneFlagKey = "CutsceneSeen";

        private void OnEnable()
        {
            if (proceedButton != null)
                proceedButton.onClick.AddListener(OnProceedClicked);
        }

        private void OnDisable()
        {
            if (proceedButton != null)
                proceedButton.onClick.RemoveListener(OnProceedClicked);
        }

        private void OnProceedClicked()
        {
            // Save the flag only when button is pressed
            PlayerPrefs.SetInt(cutsceneFlagKey, 1);
            PlayerPrefs.Save();

            // Go to BaseScreen
            GameBootstrap.SceneFlow.GoToBaseScreen();
        }
    }
}
