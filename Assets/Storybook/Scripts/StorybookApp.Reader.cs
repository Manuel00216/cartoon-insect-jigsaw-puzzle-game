using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CartoonInsectJigsaw
{
    public sealed partial class StorybookApp
    {
        private const float PageGutter = 24;
        private const float PageWidth = 752;
        private const float PageTop = 28;
        private const float PageHeight = 720;
        private const float LeftPageX = 36;
        private const float RightPageX = 812;
        private static readonly Vector2 BoardOrigin = new(837, 203);
        private const float BoardSide = 470;
        private const float TrayX = 1322;
        private const float TrayWidth = 218;
        private RectTransform readerLayout;
        private float readerWidth = Width;
        private float readerPageExpansion;
        private float readerBoardSide = BoardSide;
        private float readerTrayX = TrayX;
        private float readerTrayWidth = TrayWidth;
        private Vector2 ReaderBoardOrigin => new(RightPageX + readerPageExpansion + 25, BoardOrigin.y);
        private float ReaderRightPageX => RightPageX + readerPageExpansion;
        private float ReaderPageWidth => PageWidth + readerPageExpansion;
        private Vector2 ActiveBoardOrigin => challengeIndex >= 0 ? new(98, 202) : ReaderBoardOrigin;
        private float ActiveBoardSide => challengeIndex >= 0 ? 568f : readerBoardSide;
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
        private TextMeshProUGUI lessonPrompt;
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

            // Use the full safe height on phones. The previous 0.92 inset left
            // unnecessary space around the spread and reduced touch targets.
            SetScreen(timed ? "Timed Replay Screen" : "Story Reader Screen", drawDefaultFrame: false);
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

            ConfigureReaderLayout();
            ApplyReaderBackdrop();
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

        private void ConfigureReaderLayout()
        {
            Rect usableArea = lastSafeArea.width > 0 && lastSafeArea.height > 0
                ? lastSafeArea : new Rect(0, 0, lastSize.x, lastSize.y);
            readerWidth = WideContentWidth(usableArea);
            readerPageExpansion = (readerWidth - Width) * .5f;
            readerBoardSide = Mathf.Min(540, BoardSide + readerPageExpansion * .25f);
            readerTrayWidth = TrayWidth + readerPageExpansion * .7f;
            readerTrayX = ReaderBoardOrigin.x + readerBoardSide + 25;

            // Center the spread in the safe landscape viewport. The two leaves
            // expand equally; the square puzzle board stays square and its tray
            // gains width for larger, easier-to-see pieces on wide phones.
            screen.anchorMin = screen.anchorMax = screen.pivot = new Vector2(.5f, .5f);
            screen.anchoredPosition = Vector2.zero;
            screen.sizeDelta = new Vector2(readerWidth, Height);
            readerLayout = screen;
        }

        private float ReaderCenteredX(float x) => readerWidth * .5f + (x - Width * .5f) * readerWidth / Width;
        private float ReaderCenteredWidth(float width) => width * readerWidth / Width;

        private void DrawReader(bool timed)
        {
            DrawOpenBookSpread();
            float extra = readerPageExpansion;
            float libraryWidth = pageIndex > 0 && !timed ? 240 : 330;
            BookUI.Button(readerLayout, "Library", ReaderCenteredX(260), 785,
                ReaderCenteredWidth(libraryWidth), 70, BookUI.Teal, BookUI.White,
                () => TurnPage(ShowLibrary));
            if (pageIndex > 0 && !timed)
                BookUI.Button(readerLayout, "Previous", ReaderCenteredX(528), 785,
                    ReaderCenteredWidth(260), 70, BookUI.Cream, BookUI.Ink,
                    () => TurnStoryPage(() => ShowReader(pageIndex - 1, false), forward: false));
            float peekX = pageIndex > 0 && !timed ? 812 : 635;
            float peekWidth = pageIndex > 0 && !timed ? 260 : 330;
            peek = BookUI.Button(readerLayout, "Peek", ReaderCenteredX(peekX), 785,
                ReaderCenteredWidth(peekWidth), 70, BookUI.Gold, BookUI.Ink, Peek);
            replay = BookUI.Button(readerLayout, "Timed Replay", ReaderCenteredX(peekX), 785,
                ReaderCenteredWidth(peekWidth), 70, BookUI.Gold, BookUI.Ink,
                () => TurnStoryPage(() => ShowReader(pageIndex, true)));
            replay.gameObject.SetActive(false);
            float nextX = pageIndex > 0 && !timed ? 1096 : 1010;
            float nextWidth = pageIndex > 0 && !timed ? 260 : 330;
            string label = timed ? "Back to Story" : pageIndex + 1 == CurrentBook.pages.Length ? "Finish Book" : "Next";
            next = BookUI.Button(readerLayout, label, ReaderCenteredX(nextX), 785,
                ReaderCenteredWidth(nextWidth), 70, BookUI.Teal, BookUI.White,
                timed ? ReturnToStory : () => GoNext());
            if (!timed) next.interactable = false;

            // The page reads like a printed picture book: a title plaque, short story,
            // full-width illustration, and a small lesson ribbon layered over the art.
            float leftContentShift = 0;
            float leftContentGrowth = extra * .5f;
            BookUI.Panel(readerLayout, "Book title plaque shadow", 116 + leftContentShift, 48,
                580 + leftContentGrowth, 58, BookUI.Shadow);
            BookUI.Panel(readerLayout, "Book title plaque", 110 + leftContentShift, 42,
                580 + leftContentGrowth, 58, BookUI.Cream);
            BookUI.Text(readerLayout, "Book title", CurrentBook.title.ToUpperInvariant(),
                126 + leftContentShift, 47, 548 + leftContentGrowth, 48, 30,
                BookUI.Body, TextAlignmentOptions.Center, true, 23);
            BookUI.Text(readerLayout, "Page title", CurrentPage.title,
                76 + leftContentShift, 115, 672 + leftContentGrowth, 66, 49, BookUI.Ink,
                TextAlignmentOptions.Center, true, 34);
            BookUI.Text(readerLayout, "Story passage", CurrentPage.story,
                91 + leftContentShift, 185, 642 + leftContentGrowth, 106, 34, BookUI.Body,
                TextAlignmentOptions.TopLeft, false, 27);

            float artX = 70 + leftContentShift;
            float artWidth = 670 + leftContentGrowth;
            BookUI.Panel(readerLayout, "Story illustration shadow", artX - 3, 304,
                artWidth + 16, 376, BookUI.Shadow);
            BookUI.Panel(readerLayout, "Story illustration frame", artX - 8, 298,
                artWidth + 16, 376, BookUI.Gold);
            UnityEngine.UI.RawImage vignette = BookUI.Picture(readerLayout, "Story illustration", illustration,
                artX, 306, artWidth, 360);
            vignette.uvRect = BookUI.CropToAspect(CurrentPage.UVWindow, artWidth / 360f);

            float ribbonX = 122 + leftContentShift;
            float ribbonWidth = 554 + leftContentGrowth;
            BookUI.Panel(readerLayout, "Learning ribbon shadow", ribbonX + 6, 607,
                ribbonWidth, 66, BookUI.Shadow);
            BookUI.Panel(readerLayout, "Learning moment ribbon", ribbonX, 601,
                ribbonWidth, 66, BookUI.Cream);
            BookUI.Panel(readerLayout, "Learning ribbon accent", ribbonX, 601, 6, 66, BookUI.Gold, false);
            BookUI.Text(readerLayout, "Lesson label", "DID YOU KNOW?", 145 + leftContentShift,
                607, 143, 54, 23, BookUI.Teal,
                TextAlignmentOptions.Center, true, 18);
            BookUI.Panel(readerLayout, "Lesson divider", 296 + leftContentShift, 614, 3, 40, BookUI.Gold, false);
            lessonPrompt = BookUI.Text(readerLayout, "Lesson prompt", "Finish the picture to reveal a fun fact.",
                311 + leftContentShift, 608, 345 + leftContentGrowth, 52, 23, BookUI.Body,
                TextAlignmentOptions.Left, false, 17);
            payoffText = BookUI.Text(readerLayout, "Illustration payoff", "",
                311 + leftContentShift, 608, 345 + leftContentGrowth, 52, 22,
                BookUI.Teal, TextAlignmentOptions.Left, true, 16);
            payoffText.gameObject.SetActive(false);

            int leftFolio = pageIndex * 2 + 1;
            int rightFolio = leftFolio + 1;
            BookUI.Text(readerLayout, "Left printed page number", leftFolio.ToString(), 63, 694, 44, 38, 28,
                BookUI.Body, TextAlignmentOptions.Left, false, 24);
            BookUI.Text(readerLayout, "Right printed page number", rightFolio.ToString(),
                ReaderRightPageX + ReaderPageWidth - 71, 694, 44, 38, 28,
                BookUI.Body, TextAlignmentOptions.Right, false, 24);

            BookUI.Button(readerLayout, "Settings", ReaderRightPageX + ReaderPageWidth - 130, 45,
                110, 52, BookUI.Cream, BookUI.Ink, ShowSettings);
            BookUI.Text(readerLayout, "Puzzle page heading", "BUILD THE PICTURE",
                ReaderRightPageX + 30, 91, ReaderPageWidth - 60, 48, 35,
                BookUI.Ink, TextAlignmentOptions.Center, true, 25);
            statusText = BookUI.Text(readerLayout, "Puzzle status", "",
                ReaderRightPageX + 30, 139, ReaderPageWidth - 60, 34, 24,
                BookUI.Teal, TextAlignmentOptions.Left, true, 21);

            BookUI.Panel(readerLayout, "Board shadow", ReaderBoardOrigin.x - 15, ReaderBoardOrigin.y - 15,
                readerBoardSide + 30, readerBoardSide + 30, BookUI.Shadow);
            BookUI.Panel(readerLayout, "Wooden puzzle board", ReaderBoardOrigin.x - 9, ReaderBoardOrigin.y - 9,
                readerBoardSide + 18, readerBoardSide + 18, BookUI.Wood);
            BookUI.Panel(readerLayout, "Puzzle recess", ReaderBoardOrigin.x, ReaderBoardOrigin.y,
                readerBoardSide, readerBoardSide, BookUI.Cream, false);
            BookUI.Panel(readerLayout, "Tray shadow", readerTrayX - 7, 176, readerTrayWidth, 500, BookUI.Shadow);
            BookUI.Panel(readerLayout, "Piece tray", readerTrayX, 170, readerTrayWidth, 500, BookUI.Sage);
            BookUI.Text(readerLayout, "Tray label", "PIECES", readerTrayX + 9, 181, readerTrayWidth - 18, 43, 27,
                BookUI.Ink, TextAlignmentOptions.Center, true, 21);
            if (timed) peek.gameObject.SetActive(false);
        }

        private void DrawOpenBookSpread()
        {
            // Keep the book frame around the paper leaves only. The controls dock sits below it.
            float pageWidth = ReaderPageWidth;
            float rightPageX = ReaderRightPageX;
            float spreadWidth = readerWidth - 24;
            float dockWidth = Mathf.Min(Width - 408 + readerPageExpansion * 2, readerWidth - 48);
            float dockX = (readerWidth - dockWidth) * .5f;
            BookUI.Panel(readerLayout, "Book cover shadow", 18, 30, readerWidth - 36, 738, BookUI.Shadow);
            BookUI.Panel(readerLayout, "Walnut hardcover", 12, 12, spreadWidth, 748, BookUI.Body);
            BookUI.Panel(readerLayout, "Gold cover inset", 18, 18, readerWidth - 36, 736, BookUI.Gold);
            BookUI.Panel(readerLayout, "Page bed", 25, 25, readerWidth - 50, 722, new Color(.76f, .58f, .36f, 1f));

            // The two paper leaves share the same dimensions; only the binding occupies the center.
            BookUI.Panel(readerLayout, "Left page shadow", LeftPageX, PageTop + 7, ReaderPageWidth,
                PageHeight - 10, BookUI.Shadow);
            BookUI.Panel(readerLayout, "Right page shadow", rightPageX, PageTop + 7, pageWidth, PageHeight - 10, BookUI.Shadow);
            BookUI.Panel(readerLayout, "Left story page", LeftPageX, PageTop, PageWidth + readerPageExpansion, PageHeight, BookUI.Paper);
            BookUI.Panel(readerLayout, "Right puzzle page", rightPageX, PageTop, pageWidth, PageHeight, BookUI.Paper);
            BookUI.Panel(readerLayout, "Book gutter shadow", LeftPageX + PageWidth + readerPageExpansion - 2, PageTop + 8,
                PageGutter + 4, PageHeight - 18, new Color(.37f, .25f, .15f, .18f), false);
            BookUI.Panel(readerLayout, "Book center fold", LeftPageX + PageWidth + readerPageExpansion + 10, PageTop + 7,
                4, PageHeight - 16, new Color(.73f, .58f, .39f, .70f), false);
            BookUI.Panel(readerLayout, "Left fold highlight", LeftPageX + PageWidth + readerPageExpansion - 6, PageTop + 18,
                3, PageHeight - 38, new Color(1f, .98f, .88f, .85f), false);

            BookUI.Panel(readerLayout, "Control dock shadow", dockX + 6, 792, dockWidth - 12, 80, BookUI.Shadow);
            BookUI.Panel(readerLayout, "Control dock gold trim", dockX, 776, dockWidth, 96, BookUI.Gold);
            BookUI.Panel(readerLayout, "Control dock", dockX + 7, 783, dockWidth - 14, 82, BookUI.Spine);
        }

        private void ApplyReaderBackdrop()
        {
            Color theme = ReaderThemeColor();
            backdrop.color = theme;
            SetBackdropArt(illustration, CurrentPage.UVWindow, new Color(1f, 1f, 1f, .82f));
        }

        private Color ReaderThemeColor()
        {
            return CurrentBook?.id switch
            {
                "dogs" => BookUI.Hex(0x64B9B8),
                "insects" => BookUI.Hex(0x82B44D),
                "water" => BookUI.Hex(0x55AFCB),
                "seed" => BookUI.Hex(0xA9B64F),
                "park" => BookUI.Hex(0x55A892),
                "forest" => BookUI.Hex(0x548568),
                "stars" => BookUI.Hex(0x586590),
                "market" => BookUI.Hex(0xD69A45),
                _ => BookUI.Sky
            };
        }

        private static Rect BookCoverUV(int index)
        {
            float[] x = { 48, 451, 843, 1238 };
            float[] widths = { 385, 376, 379, 384 };
            bool firstRow = index < 4;
            float y = firstRow ? 166 : 531;
            float height = firstRow ? 330 : 349;
            return BookUI.AtlasUV(x[index % 4], y, widths[index % 4], height, 1672, 941);
        }

        private void DrawPuzzle()
        {
            bool challenge = challengeIndex >= 0;
            RectTransform puzzleParent = challenge ? screen : readerLayout;
            float layoutWidth = challenge ? Width : readerWidth;
            puzzleLayer = BookUI.Rect("Puzzle pieces", puzzleParent, Vector2.zero, new(layoutWidth, Height));
            pieces = new JigsawPieceView[shapes.Length];
            ghosts = new JigsawPieceView[shapes.Length];
            trayPositions = new Vector2[shapes.Length];
            int[] trayOrder = Shuffle(shapes.Length);
            int trayColumns = challenge ? (shapes.Length <= 12 ? 3 : 6) : (shapes.Length <= 6 ? 2 : 3);
            int trayRows = Mathf.CeilToInt(shapes.Length / (float)trayColumns);
            float trayX = challenge ? 805 : readerTrayX + 12;
            float trayY = challenge ? 275 : 248;
            float trayContentWidth = challenge ? 682 : readerTrayWidth - 24;
            float trayContentHeight = challenge ? 488 : 430;
            Vector2 slotSize = new(trayContentWidth / trayColumns, trayContentHeight / trayRows);
            Vector2 largest = Vector2.zero;
            foreach (PieceShape shape in shapes) largest = Vector2.Max(largest, shape.Bounds.size);
            traySide = Mathf.Min(challenge ? ActiveBoardSide : readerBoardSide, (slotSize.x - 12) / largest.x,
                (slotSize.y - 14) / largest.y);
            for (int id = 0; id < shapes.Length; id++)
            {
                int slot = trayOrder[id];
                trayPositions[id] = new Vector2(trayX + (slot % trayColumns + .5f) * slotSize.x,
                    trayY + (slot / trayColumns + .5f) * slotSize.y);
                ghosts[id] = NewPiece($"Outline {id}", id, faintArt, faintSeam, null);
                ghosts[id].Layout(TargetCenter(id), ActiveBoardSide);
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

        private Vector2 TargetCenter(int id) => ActiveBoardOrigin + shapes[id].Center * ActiveBoardSide;

        private void PlacePiece(JigsawPieceView piece)
        {
            piece.Layout(TargetCenter(piece.Id), ActiveBoardSide);
            piece.raycastTarget = false;
            ghosts[piece.Id].gameObject.SetActive(false);
        }

        internal void BeginDrag(JigsawPieceView piece, PointerEventData pointer)
        {
            if (pointer.button != PointerEventData.InputButton.Left || transitioning || showingChallengeDemo ||
                settings != null || paused ||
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
                piece.Layout(center, ActiveBoardSide);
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
            {
                if (challengeIndex >= 0) CompleteChallenge();
                else RevealPage(true);
            }
            else
                RefreshStatus();
        }

        private bool PointerAnchor(JigsawPieceView piece, PointerEventData pointer, out Vector2 center)
        {
            bool valid = RectTransformUtility.ScreenPointToLocalPointInRectangle(puzzleLayer, pointer.position,
                pointer.pressEventCamera, out Vector2 point);
            PieceShape shape = shapes[piece.Id];
            Vector2 leading = (shape.Center - shape.Bounds.min) * ActiveBoardSide;
            Vector2 trailing = (shape.Bounds.max - shape.Center) * ActiveBoardSide;
            float contentWidth = challengeIndex >= 0 ? Width : readerWidth;
            center = new Vector2(
                Mathf.Clamp(point.x, leading.x, contentWidth - trailing.x),
                Mathf.Clamp(-point.y - DragLift, leading.y, Height - trailing.y));
            return valid;
        }

        private int Candidate(Vector2 point)
        {
            Vector2 location = (point - ActiveBoardOrigin) / ActiveBoardSide;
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
            if (Round?.Status != PuzzleStatus.Playing || transitioning || showingChallengeDemo) return;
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
            if (!Round.Timed || transitioning || showingChallengeDemo || settings != null || paused || !focused) return;
            Round.AdvanceClock(Time.unscaledDeltaTime);
            if (Round.Status == PuzzleStatus.TimeExpired)
            {
                CancelDrag();
                RefreshStatus();
                if (challengeIndex >= 0) ShowChallengeTimeout();
                else ShowTimeUp();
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
            if (challengeIndex >= 0)
            {
                statusText.text = FormatChallengeTime(displayedSeconds);
                statusText.color = displayedSeconds <= 10 ? BookUI.Coral : BookUI.Ink;
                return;
            }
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
                () => TurnStoryPage(() => ShowReader(pageIndex, true)));
        }

        private void RevealPage(bool animate)
        {
            puzzleLayer.gameObject.SetActive(false);
            peek.interactable = false;
            peek.gameObject.SetActive(false);
            next.interactable = true;
            replay.gameObject.SetActive(!Round.Timed);
            payoffText.text = CurrentPage.payoff;
            if (lessonPrompt != null) lessonPrompt.gameObject.SetActive(false);
            payoffText.gameObject.SetActive(true);
            statusText.color = BookUI.Teal;
            statusText.text = Round.Timed ? "Timed Replay complete!" : "Picture complete!";
            RectTransform artParent = challengeIndex >= 0 ? screen : readerLayout;
            Vector2 artOrigin = ActiveBoardOrigin;
            float artSide = ActiveBoardSide;
            var art = BookUI.GraphicRect("Completed illustration", artParent, artOrigin, new(artSide, artSide))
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

        private void TurnStoryPage(Action action, bool forward = true)
        {
            if (transitioning) return;
            storyAudio.Click();
            StartCoroutine(StoryPageTurn(action, forward));
        }

        private IEnumerator StoryPageTurn(Action action, bool forward)
        {
            transitioning = true;
            CancelDrag();
            float leafWidth = forward ? ReaderPageWidth : PageWidth + readerPageExpansion;
            float hingeX = forward ? RightPageX : LeftPageX + PageWidth;
            RectTransform leaf = BookUI.Rect("Turning page leaf", stage,
                new(hingeX, PageTop), new(leafWidth, PageHeight));
            leaf.pivot = new Vector2(forward ? 0 : 1, .5f);
            leaf.anchorMin = leaf.anchorMax = new Vector2(0, 1);
            leaf.anchoredPosition = new Vector2(hingeX, -(PageTop + PageHeight * .5f));
            var paper = leaf.gameObject.AddComponent<UnityEngine.UI.Image>();
            paper.color = BookUI.Paper;
            paper.raycastTarget = true;
            var front = BookUI.Rect("Turning page front", leaf, Vector2.zero, new(leafWidth, PageHeight));
            UnityEngine.UI.Image frontPaper = front.gameObject.AddComponent<UnityEngine.UI.Image>();
            frontPaper.color = BookUI.Paper;
            frontPaper.raycastTarget = false;
            float outerShadeX = forward ? leafWidth - 10 : 0;
            BookUI.Panel(front, "Turning page outer edge shade", outerShadeX, 0, 10, PageHeight,
                new Color(.24f, .18f, .12f, .20f), false);
            var frontTitle = BookUI.Text(front, "Turning page title", CurrentPage?.title ?? "Story page",
                48, 38, leafWidth - 96, 58, 33, BookUI.Ink, TextAlignmentOptions.Center, true, 24);
            frontTitle.raycastTarget = false;
            if (illustration != null && CurrentPage != null)
            {
                UnityEngine.UI.RawImage art = BookUI.Picture(front, "Turning page illustration", illustration,
                    46, 122, leafWidth - 92, 470);
                art.uvRect = BookUI.CropToAspect(CurrentPage.UVWindow, (leafWidth - 92) / 470f);
            }
            var back = BookUI.Rect("Turning page back", leaf, Vector2.zero, new(leafWidth, PageHeight));
            var backPaper = back.gameObject.AddComponent<UnityEngine.UI.Image>();
            backPaper.color = new Color(.95f, .88f, .72f, 1f);
            backPaper.raycastTarget = false;
            float innerShadeX = forward ? 0 : leafWidth - 12;
            BookUI.Panel(back, "Page back inner edge", innerShadeX, 0, 12, PageHeight,
                new Color(.72f, .55f, .35f, .28f), false);
            back.gameObject.SetActive(false);

            const float turnDuration = .66f;
            float elapsed = 0;
            bool switched = false;
            leaf.localRotation = Quaternion.identity;
            while (elapsed < turnDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.SmoothStep(0, 1, Mathf.Clamp01(elapsed / turnDuration));
                float angle = (forward ? -180f : 180f) * t;
                leaf.localRotation = Quaternion.Euler(0, angle, 0);
                if (!switched && t >= .5f)
                {
                    front.gameObject.SetActive(false);
                    back.gameObject.SetActive(true);
                    action();
                    leaf.transform.SetAsLastSibling();
                    switched = true;
                }
                yield return null;
            }

            if (!switched) action();
            leaf.localRotation = Quaternion.identity;

            leaf.gameObject.SetActive(false);
            Destroy(leaf.gameObject);
            transitioning = false;
        }

        private void ReturnToStory() => TurnStoryPage(() => ShowReader(pageIndex, false), forward: false);

        private void GoNext()
        {
            if (Round?.Status != PuzzleStatus.Solved || Round.Timed) return;
            if (pageIndex + 1 < CurrentBook.pages.Length)
                TurnStoryPage(() => ShowReader(pageIndex + 1, false));
            else
                TurnStoryPage(ShowChapterEnding);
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
