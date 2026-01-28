using UnityEngine;
using UnityEngine.UI;

namespace PetrushevskiApps.MemoryGame.Scripts.UserInterface
{
    public abstract class ButtonView : MonoBehaviour
    {
        [SerializeField]
        private Button _button;

        private void OnEnable()
        {
            _button.onClick.AddListener(ButtonClicked);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(ButtonClicked);
        }

        protected abstract void ButtonClicked();
    }
}