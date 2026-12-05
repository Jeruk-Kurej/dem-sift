using UnityEngine;
using UnityEngine.UI;

namespace DEMSIFT.Training
{
    [RequireComponent(typeof(RectTransform), typeof(Graphic))]
    public class BrushCursor : MonoBehaviour
    {
        [SerializeField] private BrushInput input;
        [SerializeField] private BrushingController controller;
        [SerializeField] private float idleScale = 0.9f;
        [SerializeField] private float brushingScale = 1.05f;
        [SerializeField] private float scaleSpeed = 12f;

        private RectTransform rectTransform;
        private RectTransform parentRect;
        private Graphic graphic;
        private bool finished;

        private void Awake()
        {
            rectTransform = (RectTransform)transform;
            parentRect = (RectTransform)transform.parent;
            graphic = GetComponent<Graphic>();
        }

        private void OnEnable()
        {
            controller.Completed += Finish;
        }

        private void OnDisable()
        {
            controller.Completed -= Finish;
            Cursor.visible = true;
        }

        private void Finish()
        {
            finished = true;
        }

        private void LateUpdate()
        {
            bool visible = !finished && input.HasPosition;
            graphic.enabled = visible;
            Cursor.visible = !visible;
            if (!visible) return;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, input.ScreenPosition, null, out Vector2 point);
            rectTransform.anchoredPosition = point;

            float target = input.IsBrushing ? brushingScale : idleScale;
            float scale = Mathf.Lerp(rectTransform.localScale.x, target, scaleSpeed * Time.unscaledDeltaTime);
            rectTransform.localScale = Vector3.one * scale;
        }
    }
}
