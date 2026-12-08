using System.Collections.Generic;
using UnityEngine;

namespace SnoozeTest.UI
{
    /// <summary>
    /// Opens popups from their prefabs. A popup is created when it is shown and forgotten once it closes;
    /// asking for a popup that is already open gives back the open one instead of a second copy.
    /// </summary>
    public class PopupLauncher : MonoBehaviour
    {
        [Tooltip("Where popups are created. If empty, they are created under this object.")]
        [SerializeField] private Transform popupParent;

        private readonly Dictionary<PopupBase, PopupBase> _openPopups = new Dictionary<PopupBase, PopupBase>();

        /// <summary>Creates and opens the popup, or returns it if it is already open. Returns null if no prefab is given.</summary>
        public T Show<T>(T prefab) where T : PopupBase
        {
            if (!IsGiven(prefab)) return null;
            if (TryFindOpen(prefab, out T open)) return open;
            T popup = Create(prefab);
            Remember(prefab, popup);
            popup.Open();
            return popup;
        }

        private bool IsGiven(PopupBase prefab)
        {
            if (prefab != null) return true;
            Debug.LogError("[Popups] No popup prefab was given, so nothing opens.", this);
            return false;
        }

        private bool TryFindOpen<T>(T prefab, out T open) where T : PopupBase
        {
            open = _openPopups.TryGetValue(prefab, out PopupBase found) && !found.IsClosing ? (T)found : null;
            return open != null;
        }

        private T Create<T>(T prefab) where T : PopupBase =>
            Instantiate(prefab, popupParent != null ? popupParent : transform);

        private void Remember(PopupBase prefab, PopupBase popup)
        {
            _openPopups[prefab] = popup;
            popup.Closed += () => Forget(prefab, popup);
        }

        private void Forget(PopupBase prefab, PopupBase popup)
        {
            if (_openPopups.TryGetValue(prefab, out PopupBase current) && current == popup)
                _openPopups.Remove(prefab);
        }
    }
}
