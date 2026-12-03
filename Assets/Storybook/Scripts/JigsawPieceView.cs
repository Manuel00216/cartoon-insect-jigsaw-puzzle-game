using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CartoonInsectJigsaw
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class JigsawPieceView : MaskableGraphic, ICanvasRaycastFilter,
        IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        private PieceShape shape;
        private Texture2D artwork;
        private Color seam;
        private Rect textureWindow;
        private StorybookApp owner;
        public int Id { get; private set; }
        public override Texture mainTexture => artwork != null ? artwork : Texture2D.whiteTexture;

        public void Initialize(PieceShape piece, Texture2D texture, Color tint, Color edge, int id, StorybookApp app, Rect? uvWindow = null)
        {
            shape = piece;
            artwork = texture;
            color = tint;
            seam = edge;
            textureWindow = uvWindow ?? new Rect(0, 0, 1, 1);
            Id = id;
            owner = app;
            raycastTarget = app != null;
            SetAllDirty();
        }

        public void Layout(Vector2 logicalCenter, float side)
        {
            Vector2 center = logicalCenter + (shape.Bounds.center - shape.Center) * side;
            BookUI.Place(rectTransform, center - shape.Bounds.size * side * .5f, shape.Bounds.size * side);
        }

        protected override void OnPopulateMesh(VertexHelper vertices)
        {
            vertices.Clear();
            if (shape == null) return;

            foreach (Vector2 point in shape.Outline)
                AddVertex(vertices, point, color);
            for (int i = 0; i < shape.Triangles.Length; i += 3)
                vertices.AddTriangle(shape.Triangles[i], shape.Triangles[i + 1], shape.Triangles[i + 2]);

            const float inset = .0045f;
            for (int i = 0; i < shape.Outline.Length; i++)
            {
                Vector2 a = shape.Outline[i];
                Vector2 b = shape.Outline[(i + 1) % shape.Outline.Length];
                int start = vertices.currentVertCount;
                AddVertex(vertices, a, seam);
                AddVertex(vertices, b, seam);
                AddVertex(vertices, Vector2.MoveTowards(b, shape.Center, inset), seam);
                AddVertex(vertices, Vector2.MoveTowards(a, shape.Center, inset), seam);
                vertices.AddTriangle(start, start + 1, start + 2);
                vertices.AddTriangle(start, start + 2, start + 3);
            }
        }

        private void AddVertex(VertexHelper vertices, Vector2 artPoint, Color tint)
        {
            Rect rect = rectTransform.rect;
            float x = (artPoint.x - shape.Bounds.xMin) / shape.Bounds.width;
            float y = (artPoint.y - shape.Bounds.yMin) / shape.Bounds.height;
            var position = new Vector2(rect.xMin + x * rect.width, rect.yMax - y * rect.height);
            var uv = textureWindow.position + Vector2.Scale(textureWindow.size, new Vector2(artPoint.x, 1 - artPoint.y));
            vertices.AddVert(position, tint, uv);
        }

        public bool IsRaycastLocationValid(Vector2 screenPoint, Camera camera)
        {
            if (shape == null || !RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenPoint, camera, out Vector2 point))
                return false;
            Rect rect = rectTransform.rect;
            var artPoint = new Vector2(
                shape.Bounds.xMin + (point.x - rect.xMin) / rect.width * shape.Bounds.width,
                shape.Bounds.yMin + (rect.yMax - point.y) / rect.height * shape.Bounds.height);
            return shape.Contains(artPoint);
        }

        public void OnBeginDrag(PointerEventData eventData) => owner?.BeginDrag(this, eventData);
        public void OnDrag(PointerEventData eventData) => owner?.MoveDrag(this, eventData);
        public void OnEndDrag(PointerEventData eventData) => owner?.EndDrag(this, eventData);
    }
}
