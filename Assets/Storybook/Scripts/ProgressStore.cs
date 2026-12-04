using System;
using System.Collections.Generic;
using UnityEngine;

namespace CartoonInsectJigsaw
{
    public sealed class ProgressStore
    {
        public const string ProductionKey = "cartoon-insect-jigsaw.save.v1";

        [Serializable]
        private sealed class Save
        {
            public bool music = true;
            public bool effects = true;
            public bool narration;
            public bool vibration = true;
            public bool largeText;
            public List<BookProgress> books = new();
            public List<ChallengeResult> challenge = new();
        }

        [Serializable]
        private sealed class ChallengeResult
        {
            public string id;
            public float bestTime;
        }

        [Serializable]
        private sealed class BookProgress
        {
            public string id;
            public string bookmark;
            public List<PageProgress> pages = new();
        }

        [Serializable]
        private sealed class PageProgress
        {
            public string id;
            public int[] placed;
        }

        private readonly string key;
        private readonly Save data;
        public bool Music => data.music;
        public bool Effects => data.effects;
        public bool Narration => data.narration;
        public bool Vibration => data.vibration;
        public bool LargeText => data.largeText;

        public ProgressStore(string key = ProductionKey)
        {
            this.key = key;
            var stored = PlayerPrefs.GetString(key);
            if (stored.Length > 0)
            {
                try { data = JsonUtility.FromJson<Save>(stored); }
                catch (ArgumentException) { Debug.LogWarning("Storybook progress could not be read."); }
            }

            data ??= new Save();
            data.books ??= new List<BookProgress>();
            data.challenge ??= new List<ChallengeResult>();
        }

        public float? ChallengeBestTime(string id)
            => data.challenge.Find(result => result != null && result.id == id)?.bestTime;

        public void SaveChallengeResult(string id, float seconds)
        {
            var result = data.challenge.Find(entry => entry != null && entry.id == id);
            if (result != null)
            {
                if (seconds >= result.bestTime) return;
                result.bestTime = seconds;
            }
            else data.challenge.Add(new ChallengeResult { id = id, bestTime = seconds });
            Flush();
        }

        public bool HasBookmark(BookDefinition book) => FindBook(book.id)?.bookmark != null;

        public int ResumeIndex(BookDefinition book)
        {
            if (!book.IsPlayable) return 0;
            var bookmark = FindBook(book.id)?.bookmark;
            int unlocked = 0;
            while (unlocked + 1 < book.pages.Length && IsComplete(book, book.pages[unlocked]))
                unlocked++;

            int index = Array.FindIndex(book.pages, page => page.id == bookmark);
            return index < 0 ? 0 : Mathf.Min(index, unlocked);
        }

        public void Bookmark(BookDefinition book, PageDefinition page)
        {
            var progress = GetBook(book.id);
            if (progress.bookmark == page.id) return;
            progress.bookmark = page.id;
            Flush();
        }

        public int[] GetPlaced(BookDefinition book, PageDefinition page)
        {
            var pages = FindBook(book.id)?.pages;
            var stored = pages?.Find(item => item != null && item.id == page.id)?.placed;
            if (stored == null) return Array.Empty<int>();

            var unique = new HashSet<int>();
            foreach (int piece in stored)
                if (piece >= 0 && piece < page.PieceCount)
                    unique.Add(piece);
            var result = new int[unique.Count];
            unique.CopyTo(result);
            return result;
        }

        public bool IsComplete(BookDefinition book, PageDefinition page)
            => GetPlaced(book, page).Length == page.PieceCount;

        public void SavePlaced(BookDefinition book, PageDefinition page, int[] placed)
        {
            var progress = GetBook(book.id);
            var entry = progress.pages.Find(item => item != null && item.id == page.id);
            if (entry == null)
            {
                entry = new PageProgress { id = page.id };
                progress.pages.Add(entry);
            }

            entry.placed = (int[])placed.Clone();
            Flush();
        }

        public void SetAudio(bool music, bool effects)
        {
            data.music = music;
            data.effects = effects;
            Flush();
        }

        public void SetNarration(bool enabled)
        {
            data.narration = enabled;
            Flush();
        }

        public void SetVibration(bool enabled)
        {
            data.vibration = enabled;
            Flush();
        }

        public void SetLargeText(bool enabled)
        {
            data.largeText = enabled;
            Flush();
        }

        public void Flush()
        {
            PlayerPrefs.SetString(key, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }

        private BookProgress FindBook(string id) => data.books.Find(book => book != null && book.id == id);

        private BookProgress GetBook(string id)
        {
            var book = FindBook(id);
            if (book == null)
            {
                book = new BookProgress { id = id };
                data.books.Add(book);
            }

            book.pages ??= new List<PageProgress>();
            return book;
        }
    }

    public enum PuzzleStatus { Playing, Solved, TimeExpired }

    public sealed class PuzzleSession
    {
        private readonly HashSet<int> placed = new();
        public int PieceCount { get; }
        public bool Timed { get; }
        public float SecondsLeft { get; private set; }
        public PuzzleStatus Status { get; private set; }
        public int CountPlaced => placed.Count;

        public PuzzleSession(int pieceCount, int[] savedPieces, int? seconds)
        {
            PieceCount = pieceCount;
            Timed = seconds.HasValue;
            SecondsLeft = seconds.GetValueOrDefault();
            foreach (int piece in savedPieces)
                if (piece >= 0 && piece < PieceCount && !Timed)
                    placed.Add(piece);
            Status = placed.Count == PieceCount ? PuzzleStatus.Solved : PuzzleStatus.Playing;
        }

        public bool IsPlaced(int piece) => placed.Contains(piece);

        public bool TryPlace(int piece, int target)
        {
            if (Status != PuzzleStatus.Playing || piece != target || piece < 0 || piece >= PieceCount || !placed.Add(piece))
                return false;
            if (placed.Count == PieceCount) Status = PuzzleStatus.Solved;
            return true;
        }

        public void AdvanceClock(float elapsed)
        {
            if (!Timed || Status != PuzzleStatus.Playing || elapsed <= 0) return;
            SecondsLeft = Mathf.Max(0, SecondsLeft - elapsed);
            if (SecondsLeft == 0) Status = PuzzleStatus.TimeExpired;
        }

        public int[] PlacedPieces()
        {
            var result = new int[placed.Count];
            placed.CopyTo(result);
            Array.Sort(result);
            return result;
        }
    }
}
