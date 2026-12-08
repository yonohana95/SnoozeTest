using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace SnoozeTest.UI
{
    /// <summary>Slides the popup's sheet up from the bottom of the screen to open it, and back down to close it.</summary>
    public class SheetSlide : MonoBehaviour
    {
        [Tooltip("The sheet, anchored to the bottom of the screen.")]
        [SerializeField] private RectTransform sheet;

        [Tooltip("Seconds the slide takes.")]
        [Min(0.01f)]
        [SerializeField] private float duration = 0.25f;

        private Coroutine _slide;

        public void SlideIn() => StartSlide(from: 0f, to: 1f, whenDone: null);

        public void SlideOut(Action whenHidden) => StartSlide(from: 1f, to: 0f, whenHidden);

        private void StartSlide(float from, float to, Action whenDone)
        {
            if (_slide != null) StopCoroutine(_slide);
            LayoutRebuilder.ForceRebuildLayoutImmediate(sheet);
            _slide = StartCoroutine(Slide(from, to, whenDone));
        }

        private IEnumerator Slide(float from, float to, Action whenDone)
        {
            for (float time = 0f; time < duration; time += Time.unscaledDeltaTime)
            {
                ShowOpenness(Mathf.Lerp(from, to, EaseOut(time / duration)));
                yield return null;
            }
            ShowOpenness(to);
            _slide = null;
            whenDone?.Invoke();
        }

        private static float EaseOut(float t) => 1f - (1f - t) * (1f - t) * (1f - t);

        /// <summary>0 is fully hidden below the screen, 1 is fully up.</summary>
        private void ShowOpenness(float openness) =>
            sheet.anchoredPosition = new Vector2(sheet.anchoredPosition.x, -sheet.rect.height * (1f - openness));
    }
}
