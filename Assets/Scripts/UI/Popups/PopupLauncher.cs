using System.Collections.Generic;
using UnityEngine;

namespace SnoozeTest.UI
{
    /// <summary>
    /// Opens popups from their prefabs. A popup is created when it is opened and forgotten the moment it starts
    /// closing; opening a popup that is already open gives back the open one instead of a second copy.
    /// </summary>
    public class PopupLauncher : MonoBehaviour
    {
        [Tooltip("Where popups are created. If empty, they are created under this object.")]
        [SerializeField] private Transform popupParent;

        private readonly Dictionary<PopupBase, PopupBase> _openPopupByPrefab = new Dictionary<PopupBase, PopupBase>();

        /// <summary>Creates the popup from its prefab and opens it, or returns it if it is already open. Returns null if no prefab is given.</summary>
        public T Open<T>(T prefab) where T : PopupBase
        {
            if (!IsGiven(prefab)) return null;
            if (_openPopupByPrefab.TryGetValue(prefab, out PopupBase openPopup)) return (T)openPopup;
            T popup = CreatePopup(prefab);
            RememberUntilClosed(prefab, popup);
            popup.Open();
            return popup;
        }

        private bool IsGiven(PopupBase prefab)
        {
            if (prefab == null)
            {
                Debug.LogError("[Popups] No popup prefab was given, so nothing opens.", this);
                return false;
            }
            return true;
        }

        private T CreatePopup<T>(T prefab) where T : PopupBase =>
            Instantiate(prefab, popupParent != null ? popupParent : transform);

        private void RememberUntilClosed(PopupBase prefab, PopupBase popup)
        {
            _openPopupByPrefab[prefab] = popup;
            popup.Closed += () => _openPopupByPrefab.Remove(prefab);
        }
    }
}
