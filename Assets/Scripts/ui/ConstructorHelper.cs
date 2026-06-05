using UnityEngine;
using UnityEngine.UI;

namespace ui
{
    public class ConstructorHelper : MonoBehaviour
    {
        [SerializeField] private Button _beginButton;
        private TimerConstructor _timer;
        private void Start()
        {
            _timer = FindAnyObjectByType<TimerConstructor>();
            _timer.StopTimer();
            _beginButton.onClick.AddListener(Begin);
            SetConstructorSettings();
        }
        
        private void SetConstructorSettings()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void Begin()
        {
            _timer.ResumeTimer();
            gameObject.SetActive(false);
        }
    }
}