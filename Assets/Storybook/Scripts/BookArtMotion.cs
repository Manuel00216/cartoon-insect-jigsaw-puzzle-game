using UnityEngine;
using UnityEngine.UI;

namespace CartoonInsectJigsaw
{
    // Deform only the illustrated character regions, leaving lettering and controls fixed.
    [RequireComponent(typeof(CanvasRenderer))]
    internal sealed class BookArtMotion : MaskableGraphic
    {
        private Texture art;
        private string cue;
        private float time;
        private Vector2 focus;
        private Rect uvWindow = new(0, 0, 1, 1);
        public override Texture mainTexture => art != null ? art : Texture2D.whiteTexture;

        internal void Initialize(Texture image, string animation, Vector2 center = default, Rect? uv = null)
        {
            art = image;
            cue = animation;
            focus = center;
            uvWindow = uv ?? new Rect(0, 0, 1, 1);
            color = BookUI.White;
            raycastTarget = false;
            SetAllDirty();
        }

        internal void SetFrame(float elapsed)
        {
            time = elapsed;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vertices)
        {
            vertices.Clear();
            const int columns = 48;
            const int rows = 32;
            Rect rect = rectTransform.rect;
            for (int row = 0; row <= rows; row++)
            for (int column = 0; column <= columns; column++)
            {
                var localUV = new Vector2(column / (float)columns, row / (float)rows);
                Vector2 position = new(rect.xMin + localUV.x * rect.width, rect.yMin + localUV.y * rect.height);
                var textureUV = uvWindow.position + Vector2.Scale(uvWindow.size, localUV);
                vertices.AddVert(position + Offset(localUV), color, textureUV);
            }

            for (int row = 0; row < rows; row++)
            for (int column = 0; column < columns; column++)
            {
                int index = row * (columns + 1) + column;
                int upper = index + columns + 1;
                vertices.AddTriangle(index, upper, upper + 1);
                vertices.AddTriangle(index, upper + 1, index + 1);
            }
        }

        private Vector2 Offset(Vector2 point)
        {
            if (cue == "poster")
            {
                float tail = Weight(point, new(.299f, .635f), new(.055f, .105f));
                float ladybug = Weight(point, new(.118f, .55f), new(.079f, .084f));
                return new Vector2(
                    18 * tail * Mathf.Sin(time * 12f) + 20 * ladybug * Mathf.Sin(time * 3.5f),
                    8 * tail * Mathf.Sin(time * 12f) + 6 * ladybug * Mathf.Sin(time * 7f));
            }

            float life = Mathf.Clamp01(Mathf.Sin(Mathf.PI * Mathf.Clamp01(time / 1.35f)));
            Vector2 delta = point - focus;
            if (cue == "flutter")
                return new Vector2(24 * Mathf.Sign(delta.x) * Weight(point, focus, new(.43f, .35f)) *
                    Mathf.Sin(time * 19f) * life, 9 * life * Weight(point, focus, new(.45f, .38f)));

            if (cue == "float")
                return new Vector2(4 * Mathf.Sin(time * 4f) * life * Weight(point, focus, new(.4f, .4f)),
                    15 * Mathf.Sin(time * 6f) * life * Weight(point, focus, new(.42f, .44f)));

            if (cue == "grow")
            {
                float plant = Weight(point, focus, new(.46f, .48f));
                return new Vector2(4 * Mathf.Sin(time * 4.5f) * life * plant,
                    11 * Mathf.Sin(time * 8f) * life * plant);
            }

            return new Vector2(-17 * life, 8 * Mathf.Sin(time * 15) * life) *
                Weight(point, focus, new(.38f, .32f));
        }

        private static float Weight(Vector2 value, Vector2 center, Vector2 radius)
        {
            Vector2 d = value - center;
            float distance = new Vector2(d.x / radius.x, d.y / radius.y).magnitude;
            return Mathf.SmoothStep(1, 0, Mathf.Clamp01(distance));
        }
    }
}
