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
        public Rect UVWindow => new(atlasColumn / (float)Mathf.Max(1, atlasColumns),
            1f - (atlasRow + 1f) / Mathf.Max(1, atlasRows),
            1f / Mathf.Max(1, atlasColumns), 1f / Mathf.Max(1, atlasRows));
    }
}
