using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace SnoozeTest.UI
{
    /// <summary>The popup animation: slides the sheet up from the bottom of the screen to open it, and back down to close it.</summary>
    public class SheetSlide : MonoBehaviour
    {
        [Tooltip("The sheet, anchored to the bottom of the screen.")]
        [SerializeField] private RectTransform sheet;

        [Tooltip("Seconds the slide takes.")]
        [Min(0.01f)]
        [SerializeField] private float duration = 0.25f;

        private Coroutine _slide;

        /// <summary>Slides up, slowing down as it arrives.</summary>
        public void SlideIn() => StartSlide(from: 0f, to: 1f, EaseOut, onDone: null);

        /// <summary>Slides down, speeding up as it leaves the screen, then calls <paramref name="onHidden"/>.</summary>
        public void SlideOut(Action onHidden) => StartSlide(from: 1f, to: 0f, EaseIn, onDone: onHidden);

        private void StartSlide(float from, float to, Func<float, float> ease, Action onDone)
        {
            StopCurrentSlide();
            MeasureSheet();
            _slide = StartCoroutine(Slide(from, to, ease, onDone));
        }

        private void StopCurrentSlide()
        {
            if (_slide == null) return;
            StopCoroutine(_slide);
            _slide = null;
        }

        /// <summary>Lays the sheet out now, so its height is known before the first frame of the slide.</summary>
        private void MeasureSheet() => LayoutRebuilder.ForceRebuildLayoutImmediate(sheet);

        private IEnumerator Slide(float from, float to, Func<float, float> ease, Action onDone)
        {
            for (float time = 0f; time < duration; time += Time.unscaledDeltaTime)
            {
                PlaceSheet(openness: Mathf.Lerp(from, to, ease(time / duration)));
                yield return null;
            }
            PlaceSheet(openness: to);
            _slide = null;
            onDone?.Invoke();
        }

        private static float EaseOut(float t) => 1f - (1f - t) * (1f - t) * (1f - t);

        private static float EaseIn(float t) => t * t * t;

        /// <summary>Moves the sheet: openness 0 is fully hidden below the screen, 1 is fully up.</summary>
        private void PlaceSheet(float openness) =>
            sheet.anchoredPosition = new Vector2(sheet.anchoredPosition.x, -sheet.rect.height * (1f - openness));
    }
}
