using System;
using UnityEngine;
using UnityEngine.UI;

namespace SnoozeTest.UI
{
    /// <summary>
    /// What every popup shares: it slides in when opened, slides out when closed and then removes itself, so a
    /// closed popup is never kept in memory. Each popup gets its own data through its own Setup method.
    /// </summary>
    public abstract class PopupBase : MonoBehaviour
    {
        [Tooltip("Slides the popup in and out. If empty, the popup appears and disappears at once.")]
        [SerializeField] private SheetSlide sheetSlide;

        [Tooltip("Optional: a button that closes the popup.")]
        [SerializeField] private Button closeButton;

        /// <summary>Fires once, just before the closed popup is removed.</summary>
        public event Action Closed;

        /// <summary>True once Close was called; the popup is on its way out.</summary>
        public bool IsClosing { get; private set; }

        /// <summary>Shows the popup and slides it in.</summary>
        public void Open()
        {
            gameObject.SetActive(true);
            if (sheetSlide != null) sheetSlide.SlideIn();
            OnOpened();
        }

        /// <summary>Slides the popup out, then removes it. Calling it again while it is closing does nothing.</summary>
        public void Close()
        {
            if (IsClosing) return;
            IsClosing = true;
            OnClosing();
            SlideOutThenRemove();
        }

        protected virtual void Awake()
        {
            if (closeButton != null) closeButton.onClick.AddListener(Close);
        }

        /// <summary>Called right after the popup starts opening.</summary>
        protected virtual void OnOpened() { }

        /// <summary>Called once when the popup starts closing.</summary>
        protected virtual void OnClosing() { }

        private void SlideOutThenRemove()
        {
            if (sheetSlide != null) sheetSlide.SlideOut(Remove);
            else Remove();
        }

        private void Remove()
        {
            Closed?.Invoke();
            Destroy(gameObject);
        }
    }
}
