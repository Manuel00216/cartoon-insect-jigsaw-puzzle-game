using System.Collections.Generic;
using UnityEngine;

namespace CartoonInsectJigsaw
{
    public sealed class PieceShape
    {
        public Vector2[] Outline { get; }
        public int[] Triangles { get; }
        public Rect Bounds { get; }
        public Vector2 Center { get; }

        internal PieceShape(List<Vector2> outline, Vector2 center)
        {
            Outline = outline.ToArray();
            Center = center;
            Vector2 minimum = Outline[0];
            Vector2 maximum = minimum;
            foreach (Vector2 point in Outline)
            {
                minimum = Vector2.Min(minimum, point);
                maximum = Vector2.Max(maximum, point);
            }

            Bounds = Rect.MinMaxRect(minimum.x, minimum.y, maximum.x, maximum.y);
            Triangles = Triangulate(outline);
        }

        public bool Contains(Vector2 point)
        {
            bool inside = false;
            for (int i = 0, j = Outline.Length - 1; i < Outline.Length; j = i++)
            {
                Vector2 a = Outline[i];
                Vector2 b = Outline[j];
                if ((a.y > point.y) != (b.y > point.y) &&
                    point.x < (b.x - a.x) * (point.y - a.y) / (b.y - a.y) + a.x)
                    inside = !inside;
            }
            return inside;
        }

        private static int[] Triangulate(List<Vector2> outline)
        {
            var remaining = new List<int>();
            var triangles = new List<int>();
            for (int i = 0; i < outline.Count; i++) remaining.Add(i);

            while (remaining.Count > 3)
            {
                bool foundEar = false;
                for (int i = 0; i < remaining.Count; i++)
                {
                    int a = remaining[(i + remaining.Count - 1) % remaining.Count];
                    int b = remaining[i];
                    int c = remaining[(i + 1) % remaining.Count];
                    if (Side(outline[a], outline[b], outline[c]) <= 0.0000001f) continue;

                    bool occupied = false;
                    foreach (int point in remaining)
                    {
                        if (point == a || point == b || point == c) continue;
                        Vector2 p = outline[point];
                        if (Side(outline[a], outline[b], p) >= 0 && Side(outline[b], outline[c], p) >= 0 &&
                            Side(outline[c], outline[a], p) >= 0)
                        {
                            occupied = true;
                            break;
                        }
                    }

                    if (occupied) continue;
                    triangles.Add(a);
                    triangles.Add(b);
                    triangles.Add(c);
                    remaining.RemoveAt(i);
                    foundEar = true;
                    break;
                }
                if (!foundEar) throw new System.InvalidOperationException("Invalid jigsaw outline.");
            }

            triangles.AddRange(remaining);
            return triangles.ToArray();
        }

        private static float Side(Vector2 a, Vector2 b, Vector2 p)
            => (b.x - a.x) * (p.y - a.y) - (b.y - a.y) * (p.x - a.x);
    }

    public static class JigsawGeometry
    {
        private static readonly Vector2[] TabProfile =
        {
            new(0, 0), new(.34f, 0), new(.41f, .025f), new(.423f, .055f),
            new(.381f, .109f), new(.392f, .155f), new(.43f, .192f), new(.50f, .207f),
            new(.57f, .192f), new(.608f, .155f), new(.619f, .109f), new(.577f, .055f),
            new(.59f, .025f), new(.66f, 0), new(1, 0)
        };

        public static PieceShape[] Create(int columns, int rows)
        {
            var result = new PieceShape[columns * rows];
            float width = 1f / columns;
            float height = 1f / rows;
            float depth = Mathf.Min(width, height);

            for (int y = 0; y < rows; y++)
            for (int x = 0; x < columns; x++)
            {
                Vector2 topLeft = new(x * width, y * height);
                Vector2 topRight = topLeft + new Vector2(width, 0);
                Vector2 bottomLeft = topLeft + new Vector2(0, height);
                Vector2 bottomRight = topRight + new Vector2(0, height);
                var outline = new List<Vector2>();
                AddEdge(outline, topLeft, topRight, Vector2.up, y == 0 ? 0 : Sign(x, y), depth, false);
                AddEdge(outline, topRight, bottomRight, Vector2.right, x == columns - 1 ? 0 : Sign(x + 1, y + 1), depth, false);
                AddEdge(outline, bottomLeft, bottomRight, Vector2.up, y == rows - 1 ? 0 : Sign(x, y + 1), depth, true);
                AddEdge(outline, topLeft, bottomLeft, Vector2.right, x == 0 ? 0 : Sign(x, y + 1), depth, true);
                result[y * columns + x] = new PieceShape(outline, (topLeft + bottomRight) * .5f);
            }
            return result;
        }

        private static int Sign(int x, int y) => (x + y) % 2 == 0 ? 1 : -1;

        private static void AddEdge(List<Vector2> outline, Vector2 a, Vector2 b, Vector2 normal, int sign, float depth, bool reverse)
        {
            if (sign == 0)
            {
                outline.Add(reverse ? b : a);
                return;
            }

            for (int i = 0; i < TabProfile.Length - 1; i++)
            {
                Vector2 profile = TabProfile[reverse ? TabProfile.Length - 1 - i : i];
                outline.Add(Vector2.LerpUnclamped(a, b, profile.x) + normal * (profile.y * sign * depth));
            }
        }
    }
}
