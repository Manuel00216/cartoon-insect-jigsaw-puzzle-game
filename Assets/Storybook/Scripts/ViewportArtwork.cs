using UnityEngine;

namespace CartoonInsectJigsaw
{
    [RequireComponent(typeof(UnityEngine.UI.RawImage))]
    internal sealed class ViewportArtwork : MonoBehaviour
    {
        private UnityEngine.UI.RawImage picture;
        private Rect artwork;
        private float maxVerticalOffset;

        internal void SetArtwork(Rect source, float verticalOffsetLimit = float.PositiveInfinity)
        {
            picture = GetComponent<UnityEngine.UI.RawImage>();
            artwork = source;
            maxVerticalOffset = verticalOffsetLimit;
            RefreshCrop();
        }

        private void OnRectTransformDimensionsChange() => RefreshCrop();

        private void RefreshCrop()
        {
            if (picture == null || picture.texture == null) return;
            Rect viewport = picture.rectTransform.rect;
            if (viewport.width <= 0 || viewport.height <= 0) return;
            float normalizedAspect = viewport.width / viewport.height * picture.texture.height / picture.texture.width;
            Rect cropped = BookUI.CropToAspect(artwork, normalizedAspect);
            cropped.y = Mathf.Min(cropped.y, artwork.y + maxVerticalOffset);
            picture.uvRect = cropped;
        }
    }
}
