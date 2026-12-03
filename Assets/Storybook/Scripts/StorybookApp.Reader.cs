using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CartoonInsectJigsaw
{
    public sealed partial class StorybookApp
    {
        private static readonly Vector2 BoardOrigin = new(644, 153);
        private const float BoardSide = 538;
        private float traySide;
        private const float DragLift = 14;
        private readonly Color faintArt = new(1f, .97f, .89f, .23f);
        private readonly Color faintSeam = new(.46f, .35f, .23f, .28f);
        private readonly Color solidSeam = new(.39f, .33f, .26f, .84f);
        private Texture2D illustration;
        private PieceShape[] shapes;
        private JigsawPieceView[] pieces;
        private JigsawPieceView[] ghosts;
        private Vector2[] trayPositions;
        private RectTransform puzzleLayer;
        private TextMeshProUGUI statusText;
        private TextMeshProUGUI payoffText;
        private UnityEngine.UI.Button next;
        private UnityEngine.UI.Button replay;
        private UnityEngine.UI.Button peek;
        private JigsawPieceView dragging;
        private int dragPointer;
        private int pageIndex;
        private float peekUntil;
        private int displayedSeconds;
        private RectTransform timeUp;

        private void ShowReader(int index, bool timed)
        {
            if (CurrentBook == null || !CurrentBook.IsPlayable || index < 0 || index >= CurrentBook.pages.Length)
                return;

            SetScreen(timed ? "Timed Replay Screen" : "Story Reader Screen");
            pageIndex = index;
            CurrentPage = CurrentBook.pages[index];
            illustration = CurrentPage.LoadArtwork();
            if (illustration == null)
            {
                CurrentPage = null;
                Round = null;
                BookUI.Button(screen, "Library", 61, 49, 164, 67, BookUI.Cream, BookUI.Ink, () => TurnPage(ShowLibrary));
                BookUI.Text(screen, "Missing picture", "This picture could not be loaded.", 230, 337, 1140, 110,
                    52, BookUI.Ink, TextAlignmentOptions.Center, true);
                return;
            }

            if (!timed) progress.Bookmark(CurrentBook, CurrentPage);
            Round = new PuzzleSession(CurrentPage.PieceCount, progress.GetPlaced(CurrentBook, CurrentPage),
                timed ? CurrentPage.replaySeconds : null);
            shapes = JigsawGeometry.Create(CurrentPage.columns, CurrentPage.rows);
            peekUntil = 0;
            timeUp = null;
            displayedSeconds = -1;

            DrawReader(timed);
            DrawPuzzle();
            if (Round.Status == PuzzleStatus.Solved) RevealPage(false);
            else RefreshStatus();
        }

        private void DrawReader(bool timed)
        {
            BookUI.Panel(screen, "Book gutter", 570, 115, 14, 691, BookUI.Wood, false);
            BookUI.Panel(screen, "Book gutter highlight", 584, 115, 6, 691, BookUI.Cream, false);
            BookUI.Button(screen, timed ? "Back to Story" : "Library", 61, 48, 224, 66, BookUI.Cream, BookUI.Ink,
                timed ? ReturnToStory : () => TurnPage(ShowLibrary));
            BookUI.Button(screen, "Settings", 1388, 48, 154, 66, BookUI.Cream, BookUI.Ink, ShowSettings);
            BookUI.Text(screen, "Book title", CurrentBook.title, 55, 130, 494, 100, 44, BookUI.Ink,
                TextAlignmentOptions.Left, true);
            BookUI.Panel(screen, "Story title underline", 57, 234, 122, 6, BookUI.Gold);
            BookUI.Text(screen, "Page title", CurrentPage.title, 55, 253, 500, 62, 48, BookUI.Ink,
                TextAlignmentOptions.Left, true);
            BookUI.Text(screen, "Story passage", CurrentPage.story, 55, 345, 488, 213, 42, BookUI.Body,
                TextAlignmentOptions.TopLeft, false, 34);
            payoffText = BookUI.Text(screen, "Illustration payoff", "", 56, 549, 475, 115, 35, BookUI.Teal,
                TextAlignmentOptions.TopLeft, true, 28);
            payoffText.gameObject.SetActive(false);
            BookUI.Text(screen, "Page number", $"Page {pageIndex + 1} of {CurrentBook.pages.Length}", 57, 689, 230, 55,
                31, BookUI.Ink, TextAlignmentOptions.Left, true, 24);

            if (pageIndex > 0 && !timed)
                BookUI.Button(screen, "Previous", 56, 752, 181, 62, BookUI.Cream, BookUI.Ink,
                    () => TurnPage(() => ShowReader(pageIndex - 1, false)));

            BookUI.Panel(screen, "Board shadow", 625, 145, 574, 578, BookUI.Shadow);
            BookUI.Panel(screen, "Wooden puzzle board", 625, 135, 576, 576, BookUI.Wood);
            BookUI.Panel(screen, "Puzzle recess", BoardOrigin.x, BoardOrigin.y, BoardSide, BoardSide, BookUI.Cream, false);
            BookUI.Panel(screen, "Tray shadow", 1214, 157, 325, 562, BookUI.Shadow);
            BookUI.Panel(screen, "Piece tray", 1214, 151, 325, 560, BookUI.Sage);
            BookUI.Text(screen, "Tray label", "Pieces", 1227, 154, 299, 53, 32, BookUI.Ink,
                TextAlignmentOptions.Center, true);

            statusText = BookUI.Text(screen, "Puzzle status", "", 634, 65, 732, 59, 33, BookUI.Ink,
                TextAlignmentOptions.Left, true);
            peek = BookUI.Button(screen, "Peek", 626, 751, 156, 64, BookUI.Cream, BookUI.Ink, Peek);
            replay = BookUI.Button(screen, "Timed Replay", 799, 751, 278, 64, BookUI.Cream, BookUI.Ink,
                () => TurnPage(() => ShowReader(pageIndex, true)));
            replay.gameObject.SetActive(false);
            if (timed)
                next = BookUI.Button(screen, "Back to Story", 1223, 751, 315, 64, BookUI.Teal, BookUI.White, ReturnToStory);
            else
            {
                string label = pageIndex + 1 == CurrentBook.pages.Length ? "Finish Chapter" : "Next";
                next = BookUI.Button(screen, label, 1223, 751, 315, 64, BookUI.Teal, BookUI.White, GoNext);
                next.interactable = false;
            }
        }

        private void DrawPuzzle()
        {
            puzzleLayer = BookUI.Rect("Puzzle pieces", screen, Vector2.zero, new(Width, Height));
            pieces = new JigsawPieceView[shapes.Length];
            ghosts = new JigsawPieceView[shapes.Length];
            trayPositions = new Vector2[shapes.Length];
            int[] trayOrder = Shuffle(shapes.Length);
            int trayColumns = shapes.Length <= 6 ? 2 : 3;
            int trayRows = Mathf.CeilToInt(shapes.Length / (float)trayColumns);
            Vector2 slotSize = new(308f / trayColumns, 482f / trayRows);
            Vector2 largest = Vector2.zero;
            foreach (PieceShape shape in shapes) largest = Vector2.Max(largest, shape.Bounds.size);
            traySide = Mathf.Min(235, (slotSize.x - 18) / largest.x, (slotSize.y - 18) / largest.y);
            for (int id = 0; id < shapes.Length; id++)
            {
                int slot = trayOrder[id];
                trayPositions[id] = new Vector2(1222 + (slot % trayColumns + .5f) * slotSize.x,
                    209 + (slot / trayColumns + .5f) * slotSize.y);
                ghosts[id] = NewPiece($"Outline {id}", id, faintArt, faintSeam, null);
                ghosts[id].Layout(TargetCenter(id), BoardSide);
            }

            for (int id = 0; id < shapes.Length; id++)
            {
                pieces[id] = NewPiece($"Piece {id}", id, BookUI.White, solidSeam, this);
                if (Round.IsPlaced(id))
                    PlacePiece(pieces[id]);
                else
                    pieces[id].Layout(trayPositions[id], traySide);
            }
        }

        private static int[] Shuffle(int count)
        {
            var order = new int[count];
            for (int i = 0; i < count; i++) order[i] = i;
            for (int i = count - 1; i > 0; i--)
            {
                int other = UnityEngine.Random.Range(0, i + 1);
                (order[i], order[other]) = (order[other], order[i]);
            }
            return order;
        }

        private JigsawPieceView NewPiece(string name, int id, Color tint, Color seam, StorybookApp owner)
        {
            var graphic = BookUI.GraphicRect(name, puzzleLayer, Vector2.zero, Vector2.one)
                .gameObject.AddComponent<JigsawPieceView>();
            graphic.Initialize(shapes[id], illustration, tint, seam, id, owner, CurrentPage.UVWindow);
            return graphic;
        }

        private Vector2 TargetCenter(int id) => BoardOrigin + shapes[id].Center * BoardSide;

        private void PlacePiece(JigsawPieceView piece)
        {
            piece.Layout(TargetCenter(piece.Id), BoardSide);
            piece.raycastTarget = false;
            ghosts[piece.Id].gameObject.SetActive(false);
        }

        internal void BeginDrag(JigsawPieceView piece, PointerEventData pointer)
        {
            if (pointer.button != PointerEventData.InputButton.Left || transitioning || settings != null || paused ||
                dragging != null || Round?.Status != PuzzleStatus.Playing || Round.IsPlaced(piece.Id))
                return;
            dragging = piece;
            dragPointer = pointer.pointerId;
            piece.transform.SetAsLastSibling();
            storyAudio.Click();
            MoveDrag(piece, pointer);
        }

        internal void MoveDrag(JigsawPieceView piece, PointerEventData pointer)
        {
            if (dragging == piece && pointer.pointerId == dragPointer && PointerAnchor(piece, pointer, out Vector2 center))
                piece.Layout(center, BoardSide);
        }

        internal void EndDrag(JigsawPieceView piece, PointerEventData pointer)
        {
            if (dragging != piece || pointer.pointerId != dragPointer) return;
            dragging = null;
            if (!PointerAnchor(piece, pointer, out Vector2 center) || !Round.TryPlace(piece.Id, Candidate(center)))
            {
                piece.Layout(trayPositions[piece.Id], traySide);
                return;
            }

            PlacePiece(piece);
            if (!Round.Timed) progress.SavePlaced(CurrentBook, CurrentPage, Round.PlacedPieces());
            storyAudio.Snap();
            if (Round.Status == PuzzleStatus.Solved)
                RevealPage(true);
            else
                RefreshStatus();
        }

        private bool PointerAnchor(JigsawPieceView piece, PointerEventData pointer, out Vector2 center)
        {
            bool valid = RectTransformUtility.ScreenPointToLocalPointInRectangle(puzzleLayer, pointer.position,
                pointer.pressEventCamera, out Vector2 point);
            PieceShape shape = shapes[piece.Id];
            Vector2 leading = (shape.Center - shape.Bounds.min) * BoardSide;
            Vector2 trailing = (shape.Bounds.max - shape.Center) * BoardSide;
            center = new Vector2(
                Mathf.Clamp(point.x, leading.x, Width - trailing.x),
                Mathf.Clamp(-point.y - DragLift, leading.y, Height - trailing.y));
            return valid;
        }

        private int Candidate(Vector2 point)
        {
            Vector2 location = (point - BoardOrigin) / BoardSide;
            if (location.x < 0 || location.x >= 1 || location.y < 0 || location.y >= 1) return -1;
            int x = Mathf.FloorToInt(location.x * CurrentPage.columns);
            int y = Mathf.FloorToInt(location.y * CurrentPage.rows);
            int target = y * CurrentPage.columns + x;
            Vector2 error = location - shapes[target].Center;
            return Mathf.Abs(error.x) <= .41f / CurrentPage.columns && Mathf.Abs(error.y) <= .41f / CurrentPage.rows
                ? target : -1;
        }

        private void CancelDrag()
        {
            if (dragging == null) return;
            dragging.Layout(trayPositions[dragging.Id], traySide);
            dragging = null;
        }

        private void Peek()
        {
            if (Round?.Status != PuzzleStatus.Playing || transitioning) return;
            storyAudio.Click();
            peekUntil = Time.unscaledTime + 1.65f;
            foreach (var ghost in ghosts)
                ghost.color = new Color(1f, .99f, .94f, .75f);
        }

        private void UpdateReader()
        {
            if (CurrentPage == null || Round == null || Round.Status != PuzzleStatus.Playing) return;
            if (peekUntil > 0 && Time.unscaledTime >= peekUntil)
            {
                peekUntil = 0;
                foreach (var ghost in ghosts) ghost.color = faintArt;
            }
            if (!Round.Timed || transitioning || settings != null || paused || !focused) return;
            Round.AdvanceClock(Time.unscaledDeltaTime);
            if (Round.Status == PuzzleStatus.TimeExpired)
            {
                CancelDrag();
                RefreshStatus();
                ShowTimeUp();
            }
            else if (Mathf.CeilToInt(Round.SecondsLeft) != displayedSeconds)
                RefreshStatus();
        }

        private void RefreshStatus()
        {
            if (!Round.Timed)
            {
                statusText.text = Round.CountPlaced == 0
                    ? "Drag a piece to its matching spot"
                    : $"{Round.CountPlaced} of {Round.PieceCount} pieces";
                return;
            }

            displayedSeconds = Mathf.CeilToInt(Round.SecondsLeft);
            statusText.text = $"Timed Replay   ·   {displayedSeconds / 60}:{displayedSeconds % 60:00}";
            statusText.color = displayedSeconds <= 10 ? BookUI.Coral : BookUI.Ink;
        }

        private void ShowTimeUp()
        {
            if (timeUp != null) return;
            timeUp = BookUI.Rect("Time Up Overlay", screen, Vector2.zero, new(Width, Height));
            var scrim = BookUI.Panel(timeUp, "Pause board", 0, 0, Width, Height, new Color(.08f, .18f, .20f, .67f), false);
            scrim.raycastTarget = true;
            BookUI.Panel(timeUp, "Retry panel", 404, 240, 792, 416, BookUI.Paper);
            BookUI.Text(timeUp, "Time up title", "Time’s up!", 457, 284, 686, 95, 64, BookUI.Ink,
                TextAlignmentOptions.Center, true);
            BookUI.Text(timeUp, "Saved progress message", "Your story progress is saved.", 454, 398, 692, 64, 37,
                BookUI.Body, TextAlignmentOptions.Center);
            BookUI.Button(timeUp, "Back to Story", 451, 519, 325, 76, BookUI.Cream, BookUI.Ink, ReturnToStory);
            BookUI.Button(timeUp, "Try Again", 824, 519, 325, 76, BookUI.Teal, BookUI.White,
                () => TurnPage(() => ShowReader(pageIndex, true)));
        }

        private void RevealPage(bool animate)
        {
            puzzleLayer.gameObject.SetActive(false);
            peek.interactable = false;
            next.interactable = true;
            replay.gameObject.SetActive(!Round.Timed);
            payoffText.text = CurrentPage.payoff;
            payoffText.gameObject.SetActive(true);
            statusText.color = BookUI.Teal;
            statusText.text = Round.Timed ? "Timed Replay complete!" : "Picture complete!";
            var art = BookUI.GraphicRect("Completed illustration", screen, BoardOrigin, new(BoardSide, BoardSide))
                .gameObject.AddComponent<BookArtMotion>();
            Vector2 focus = CurrentPage.animation == "flutter" || CurrentPage.animation == "float" || CurrentPage.animation == "grow"
                ? new(.52f, .58f) : new(.44f, .54f);
            art.Initialize(illustration, CurrentPage.animation, focus, CurrentPage.UVWindow);
            if (animate)
            {
                storyAudio.Solved();
                StartCoroutine(AnimatePayoff(art));
            }
        }

        private IEnumerator AnimatePayoff(BookArtMotion art)
        {
            for (float elapsed = 0; elapsed < 1.35f && art != null && art.gameObject.activeInHierarchy; elapsed += Time.unscaledDeltaTime)
            {
                art.SetFrame(elapsed);
                yield return null;
            }
            if (art != null && art.gameObject.activeInHierarchy) art.SetFrame(1.35f);
        }

        private void ReturnToStory() => TurnPage(() => ShowReader(pageIndex, false));

        private void GoNext()
        {
            if (Round?.Status != PuzzleStatus.Solved || Round.Timed) return;
            if (pageIndex + 1 < CurrentBook.pages.Length)
                TurnPage(() => ShowReader(pageIndex + 1, false));
            else
                TurnPage(ShowChapterEnding);
        }

        private void ShowChapterEnding()
        {
            CurrentPage = null;
            Round = null;
            SetScreen("Chapter Complete Screen");
            Cover(screen, CurrentBook, Array.IndexOf(catalog.books, CurrentBook), 166, 200, 516, 454);
            BookUI.Text(screen, "Chapter complete title", "Chapter complete!", 757, 234, 740, 112, 67,
                BookUI.Ink, TextAlignmentOptions.Left, true);
            BookUI.Text(screen, "Chapter completion message", CurrentBook.ending,
                759, 375, 654, 143, 42, BookUI.Body, TextAlignmentOptions.TopLeft);
            BookUI.Button(screen, "Library", 756, 590, 289, 80, BookUI.Teal, BookUI.White, () => TurnPage(ShowLibrary));
            BookUI.Button(screen, "Read Again", 1070, 590, 337, 80, BookUI.Cream, BookUI.Ink,
                () => TurnPage(() => ShowReader(0, false)));
        }
    }
}
