using System;
using UnityEngine;
using UnityEngine.UI;

namespace SnoozeTest.UI
{
    /// <summary>
    /// What every popup shares: it slides in when opened; when closed it stops taking taps, slides out and
    /// destroys itself, so a closed popup is never kept in memory. Each popup gets its own data through its own Setup method.
    /// </summary>
    public abstract class PopupBase : MonoBehaviour
    {
        [Tooltip("Slides the popup in and out. If empty, the popup appears and disappears at once.")]
        [SerializeField] private SheetSlide sheetSlide;

        [Tooltip("Optional: a button that closes the popup.")]
        [SerializeField] private Button closeButton;

        [Tooltip("On the popup root: turned off when the popup starts closing, so its buttons stop taking taps.")]
        [SerializeField] private CanvasGroup canvasGroup;

        private bool _isClosing;

        /// <summary>Fires once, the moment the popup starts closing.</summary>
        public event Action Closed;

        /// <summary>Slides the popup in.</summary>
        public void Open()
        {
            SlideIn();
            OnOpened();
        }

        /// <summary>Stops taking taps, tells listeners it is closed, slides out, then destroys the popup. A second call does nothing.</summary>
        public void Close()
        {
            if (_isClosing) return;
            _isClosing = true;
            StopTakingTaps();
            OnClosing();
            Closed?.Invoke();
            SlideOut(onHidden: DestroyPopup);
        }

        protected virtual void Awake() => ListenToCloseButton();

        /// <summary>Called right after the popup starts sliding in.</summary>
        protected virtual void OnOpened() { }

        /// <summary>Called once, when the popup starts closing.</summary>
        protected virtual void OnClosing() { }

        private void ListenToCloseButton()
        {
            if (closeButton == null) return;
            closeButton.onClick.AddListener(Close);
        }

        private void SlideIn()
        {
            if (sheetSlide == null) return;
            sheetSlide.SlideIn();
        }

        private void StopTakingTaps()
        {
            if (canvasGroup == null)
            {
                Debug.LogWarning($"[Popups] {name} has no CanvasGroup linked, so its buttons still take taps while it slides out.", this);
                return;
            }
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }

        private void SlideOut(Action onHidden)
        {
            if (sheetSlide == null)
            {
                onHidden();
                return;
            }
            sheetSlide.SlideOut(onHidden);
        }

        private void DestroyPopup() => Destroy(gameObject);
    }
}
