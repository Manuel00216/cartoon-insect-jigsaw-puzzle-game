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
        public int columns;
        public int rows;
        public int replaySeconds;
        public string animation;
        public int PieceCount => columns * rows;
        public Texture2D LoadArtwork() => Resources.Load<Texture2D>("Storybook/" + illustration);
    }
}
