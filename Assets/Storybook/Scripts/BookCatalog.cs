using System;
using UnityEngine;

namespace CartoonInsectJigsaw
{
    [Serializable]
    public sealed class BookCatalog
    {
        public BookDefinition[] books;
    }

    [Serializable]
    public sealed class BookDefinition
    {
        public string id;
        public string title;
        public string description;
        public string ending;
        public int musicKey;
        public PageDefinition[] pages;
        public bool IsPlayable => pages != null && pages.Length > 0;
    }

    [Serializable]
    public sealed class PageDefinition
    {
        public string id;
        public string title;
        public string story;
        public string payoff;
        public string illustration;
        public int atlasColumn;
        public int atlasRow;
        public int atlasColumns = 1;
        public int atlasRows = 1;
        public int columns;
        public int rows;
        public int replaySeconds;
        public string animation;
        public int PieceCount => columns * rows;
        public Texture2D LoadArtwork() => Resources.Load<Texture2D>("Storybook/" + illustration);
        public Rect UVWindow
        {
            get
            {
                float columns = Mathf.Max(1, atlasColumns);
                float rows = Mathf.Max(1, atlasRows);
                var window = new Rect(atlasColumn / columns, 1f - (atlasRow + 1f) / rows,
                    1f / columns, 1f / rows);
                if (atlasColumns <= 1 && atlasRows <= 1) return window;
                const float edgeInset = .0015f;
                return new Rect(window.x + edgeInset, window.y + edgeInset,
                    window.width - edgeInset * 2, window.height - edgeInset * 2);
            }
        }
    }
}
