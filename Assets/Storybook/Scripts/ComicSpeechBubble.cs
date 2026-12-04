using TMPro;
using UnityEngine;

namespace CartoonInsectJigsaw
{
    internal enum ComicSpeechTail
    {
        BottomLeft,
        BottomRight,
        TopCenter
    }

    /// <summary>Reusable storybook speech bubble with themed trim and configurable tail placement.</summary>
    internal static class ComicSpeechBubble
    {
        internal static RectTransform Create(Transform parent, string name, string dialogue,
            Vector2 topLeft, Vector2 size, ComicSpeechTail tail = ComicSpeechTail.BottomLeft,
            float fontSize = 33f)
        {
            RectTransform bubble = BookUI.Rect(name, parent, topLeft, size);
            Color shadow = new Color(0.20f, 0.12f, 0.07f, 0.24f);
            BookUI.Panel(bubble, "Speech bubble shadow", 5, 7, size.x, size.y, shadow);

            float tailX;
            float tailY;
            float tailAngle;
            switch (tail)
            {
                case ComicSpeechTail.TopCenter:
                    tailX = size.x * .46f;
                    tailY = 6;
                    tailAngle = 42;
                    break;
                case ComicSpeechTail.BottomRight:
                    tailX = size.x - 62;
                    tailY = size.y - 30;
                    tailAngle = 38;
                    break;
                default:
                    tailX = 23;
                    tailY = size.y - 30;
                    tailAngle = -38;
                    break;
            }

            var pointer = BookUI.Panel(bubble, "Speech tail outline", tailX, tailY, 38, 38, BookUI.Body, false);
            pointer.rectTransform.localRotation = Quaternion.Euler(0, 0, tailAngle);
            var fill = BookUI.Panel(bubble, "Speech tail paper", tailX + 5, tailY + 2, 28, 28, BookUI.Cream, false);
            fill.rectTransform.localRotation = pointer.rectTransform.localRotation;

            BookUI.Panel(bubble, "Speech bubble gold frame", 0, 0, size.x, size.y, BookUI.Gold);
            BookUI.Panel(bubble, "Speech bubble walnut border", 4, 4, size.x - 8, size.y - 8, BookUI.Body);
            BookUI.Panel(bubble, "Speech bubble paper", 8, 8, size.x - 16, size.y - 16, BookUI.Cream);
            BookUI.Text(bubble, "Character dialogue", dialogue, 22, 16, size.x - 44,
                size.y - 32, fontSize, BookUI.Body, TextAlignmentOptions.Center, true, fontSize * .67f);
            return bubble;
        }
    }
}
