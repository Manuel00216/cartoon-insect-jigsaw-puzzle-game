using System;
using System.Collections;
using TMPro;
using UnityEngine;

namespace CartoonInsectJigsaw
{
    public sealed partial class StorybookApp
    {
        private const int PuzzlesPerDifficulty = 10;
        private static readonly string[] DifficultyNames = { "Easy", "Medium", "Hard" };
        private static readonly string[] ChallengeIntros =
        {
            "The wind scattered my garden picture! Can you help me put it back together?",
            "I’m looking for the sunny meadow. Help me rebuild the picture of my flower path!",
            "My flowers are hidden in a scrambled picture. Let’s bring this garden back to life!",
            "Our trail map got mixed up! Put the pieces together so my ant friends can find home.",
            "The pond looks all jumbled. Can you help me restore this picture?",
            "I leapt right past these mixed-up meadow pieces! Can you put the scene back together?",
            "The forest path is dark. Rebuild the picture so my friends can follow my glow!",
            "I found this garden scene in pieces. Can you help me see the whole picture?",
            "The garden trail sign came apart. Fit the pieces together to reveal the way ahead!",
            "A little caterpillar is looking for a safe leaf. Can you rebuild its garden picture?",
            "I need to find my hive. Put the flower scene back together and show me the way!",
            "The moonlit garden is all mixed up. Help me put the moth’s picture together!",
            "My cricket chorus lost its garden backdrop. Can you restore the scene?",
            "The summer tree is hard to spot in these pieces. Help me reveal the cicada’s home!",
            "I’m zipping over the pond. Rebuild the picture so I can find my favorite reeds!",
            "I blend in with the branches. Can you put my woodland picture back together?",
            "I look like a leaf, but my picture is in pieces. Help me find my place!",
            "My antler-like jaws make me easy to spot. Can you restore my forest scene?",
            "I use my long snout to explore. Put my garden picture back together!",
            "I’m searching the woodland floor. Help me rebuild this picture of my home!",
            "My delicate wings are difficult to see. Can you piece together my flower scene?",
            "I’m tiny, but I have a big garden story. Help me restore my leaf picture!",
            "Our wooden home is hidden in this jumble. Can you help me rebuild the scene?",
            "I found a forest path, but its picture is mixed up. Help me put it back!",
            "I’m looking for flowers. Fit the pieces together and help me find my way!",
            "My buzzing friends are waiting nearby. Can you restore my woodland picture?",
            "My bright shell shines in the garden sun. Help me rebuild this colorful scene!",
            "We’re carrying leaves back to our nest. Put our garden picture together!",
            "My wings show beautiful patterns. Can you restore the meadow picture?",
            "I’m camouflaged among the leaves. Help me reveal my garden home!"
        };
        private static readonly string[] ChallengeGoodbyes =
        {
            "My garden is blooming again! Let’s see who needs help next.",
            "The meadow is shining! I’ll flutter ahead to the next stop.",
            "The flowers are ready for visitors! Let’s keep the trail going.",
            "Our trail is clear again! The whole ant team says thank you.",
            "The pond is beautiful again! I’ll dart along to the next stop.",
            "What a lovely meadow! I’m hopping along to see what’s next.",
            "The forest path is glowing! My friends can follow it safely now.",
            "The garden is restored! I’ll keep watch while you explore.",
            "The trail sign is complete! What a wonderful journey we made.",
            "What a leafy home! I’m ready to grow and explore.",
            "I found my hive! My bee friends will be glad to see you.",
            "The night garden is lovely. I’ll flutter along to the next stop.",
            "The garden chorus is back! Listen to the crickets sing.",
            "The tree is home again. I’ll sing through the warm summer days.",
            "I found my pond reeds! I’m off to zip around the water.",
            "My branch disguise is ready. Let’s continue along the trail.",
            "My leafy look fooled you! Thanks for finding my garden.",
            "My woodland home is restored. Let’s see what’s around the bend.",
            "My snout found the way! Thanks for rebuilding my garden.",
            "The woodland floor looks familiar again. See you at the next stop!",
            "My wings are shining in the garden. Let’s keep exploring.",
            "My leaf is back in place. Thanks for spotting me!",
            "Our wooden home is safe. The whole colony says thank you.",
            "The forest path is clear. I’ll scurry ahead to the next stop.",
            "You spotted me in the garden! I’ll buzz ahead to the next stop.",
            "My nest is safe again. I’ll watch over the garden trail.",
            "My shell is sparkling again. Let’s continue the adventure.",
            "Our leaf trail is back. The colony is on its way home!",
            "My colorful wings are ready. Let’s visit the next habitat.",
            "You found me among the leaves! Our garden journey continues."
        };
        private static readonly PageDefinition[] ChallengePuzzles =
        {
            Insect("ladybug", "Ladybug", 0, 3, 2, 120, "Ladybugs have two pairs of wings.", "scurry"),
            Insect("butterfly", "Butterfly", 1, 3, 2, 120, "A butterfly can taste with its feet.", "flutter"),
            Insect("bumblebee", "Bumblebee", 2, 3, 2, 120, "Bumblebees carry pollen between flowers.", "flutter"),
            Insect("ant", "Ant", 3, 3, 2, 120, "Many ants follow scent trails to find food.", "scurry"),
            Insect("dragonfly", "Dragonfly", 4, 3, 2, 135, "Dragonflies have four wings.", "flutter"),
            Insect("grasshopper", "Grasshopper", 5, 3, 2, 135, "A grasshopper jumps using its long back legs.", "scurry"),
            Insect("firefly", "Firefly", 6, 3, 2, 135, "Fireflies make light inside their bodies.", "float"),
            Insect("mantis", "Praying Mantis", 7, 3, 3, 150, "A praying mantis can turn its head to look around.", "scurry"),
            Insect("beetle", "Rhinoceros Beetle", 8, 3, 3, 150, "Many male rhinoceros beetles have a horn.", "scurry"),
            Insect("caterpillar", "Caterpillar", 9, 3, 3, 150, "Caterpillars grow into moths or butterflies.", "scurry"),
            Insect("honeybee", "Honeybee", 10, 4, 2, 180, "Honeybees dance to show hive-mates where flowers are.", "flutter"),
            Insect("moth", "Moth", 11, 4, 2, 180, "Many moths use their antennae to sense scents.", "flutter"),
            Insect("cricket", "Cricket", 12, 4, 2, 180, "Crickets chirp by rubbing their wings together.", "scurry"),
            Insect("cicada", "Cicada", 13, 3, 3, 180, "Cicadas make sound by vibrating special body parts.", "scurry"),
            Insect("damselfly", "Damselfly", 14, 3, 3, 180, "Many damselflies fold their wings when resting.", "flutter"),
            Insect("walking-stick", "Walking Stick", 15, 4, 3, 210, "Walking sticks camouflage themselves like twigs.", "scurry"),
            Insect("leaf-insect", "Leaf Insect", 16, 4, 3, 210, "Leaf insects look remarkably like leaves.", "scurry"),
            Insect("stag-beetle", "Stag Beetle", 17, 4, 3, 210, "Some male stag beetles have large jaws.", "scurry"),
            Insect("weevil", "Weevil", 18, 4, 3, 210, "Weevils have a long snout called a rostrum.", "scurry"),
            Insect("dung-beetle", "Dung Beetle", 19, 4, 3, 210, "Some dung beetles roll balls to carry food.", "scurry"),
            Insect("lacewing", "Lacewing", 20, 4, 4, 240, "Lacewing larvae eat aphids and other tiny pests.", "flutter"),
            Insect("aphid", "Aphid", 21, 4, 4, 240, "Some ants protect aphids in exchange for honeydew.", "scurry"),
            Insect("termite", "Termite", 22, 4, 4, 240, "Termites help break down dead wood.", "scurry"),
            Insect("earwig", "Earwig", 23, 4, 4, 240, "Earwigs have small pincers at the end of the abdomen.", "scurry"),
            Insect("wasp", "Wasp", 24, 5, 4, 270, "Many wasps help gardens by eating other insects.", "flutter"),
            Insect("hornet", "Hornet", 25, 5, 4, 270, "Some hornets make nests from paper-like wood pulp.", "flutter"),
            Insect("jewel-beetle", "Jewel Beetle", 26, 5, 4, 270, "Jewel beetles can have shiny, colorful shells.", "scurry"),
            Insect("leafcutter-ant", "Leafcutter Ant", 27, 5, 4, 270, "Leafcutter ants use leaf pieces to grow fungus for food.", "scurry"),
            Insect("swallowtail", "Swallowtail Butterfly", 28, 6, 4, 300, "Some swallowtail caterpillars use a scent gland for defense.", "flutter"),
            Insect("katydid", "Katydid", 29, 6, 4, 300, "Katydids blend in with leaves and make nighttime calls.", "scurry")
        };

        private Texture2D insectAtlas;
        private Texture2D challengeParchment;
        private Texture2D trailScenes;
        private int challengeIndex = -1;
        private bool showingChallengeDemo;
        private TextMeshProUGUI challengeHint;
        private int collectionFilter;
        private bool collectionFromChallenge;
        private RectTransform collectionEntry;

        private static PageDefinition Insect(string id, string name, int tile, int columns, int rows,
            int seconds, string fact, string animation)
        {
            return new PageDefinition
            {
                id = id, title = name, illustration = "InsectChallengeAtlas30",
                atlasColumns = 6, atlasRows = 5, atlasColumn = tile % 6, atlasRow = tile / 6,
                columns = columns, rows = rows, replaySeconds = seconds, payoff = fact, animation = animation
            };
        }

        private bool ChallengeSolved(int index) => progress.ChallengeBestTime(ChallengePuzzles[index].id).HasValue;

        private bool DifficultyUnlocked(int tier)
        {
            if (tier < 0 || tier >= DifficultyNames.Length) return false;
            for (int index = 0; index < tier * PuzzlesPerDifficulty; index++)
                if (!ChallengeSolved(index)) return false;
            return true;
        }

        private bool ChallengeUnlocked(int index)
        {
            if (index < 0 || index >= ChallengePuzzles.Length) return false;
            int tier = index / PuzzlesPerDifficulty;
            return DifficultyUnlocked(tier) &&
                (index % PuzzlesPerDifficulty == 0 || ChallengeSolved(index - 1));
        }
        private static string FormatChallengeTime(int seconds) => $"{seconds / 60}:{seconds % 60:00}";

        private void ChallengeScreen(string name, Action goBack, bool illustrated = false)
        {
            narration.Stop();
            CurrentBook = null;
            CurrentPage = null;
            Round = null;
            SetScreen(name, drawDefaultFrame: false);
            if (illustrated) DrawChallengeParchment();
            else DrawGardenBackdrop();
            if (insectAtlas == null) insectAtlas = ChallengePuzzles[0].LoadArtwork();
            backAction = goBack;
        }

        private void DrawChallengeParchment()
        {
            if (challengeParchment == null)
                challengeParchment = Resources.Load<Texture2D>(AssetFolder + "ChallengeParchment");
            backdrop.color = BookUI.Cream;
            SetBackdropArt(challengeParchment, new Rect(0, 0, 1, 1), BookUI.White);
        }

        private static Rect FitChallengeArtwork(Texture2D texture, Rect uv, float width, float height) =>
            texture == null ? uv : BookUI.CropToAspect(uv, width / height * texture.height / texture.width);

        private void DrawComicHeader(string subtitle, string backLabel, string utilityLabel, Action utilityAction)
        {
            RectTransform layout = WideScreenContent();
            RectTransform sign = BookUI.Rect("Wooden Insect Challenge sign", layout, new(524, 24), new(552, 88));
            BookUI.AnchorHorizontally(sign, Width, .5f, .5f);
            BookUI.Panel(sign, "Sign shadow", 0, 5, 552, 88, BookUI.Shadow);
            BookUI.Panel(sign, "Carved wood edge", 0, 0, 552, 88, Walnut);
            BookUI.Panel(sign, "Warm wood bevel", 6, 6, 540, 76, BookUI.Hex(0xCA8B46));
            BookUI.Panel(sign, "Wood face", 10, 10, 532, 68, BookUI.Hex(0x874D2C));
            BookUI.Panel(sign, "Wood grain", 24, 21, 504, 2, BookUI.Hex(0x9E6238), false);
            BookUI.Panel(sign, "Wood grain", 24, 68, 504, 2, BookUI.Hex(0x6D3821), false);
            BookUI.Text(sign, "Mode title", "INSECT CHALLENGE", 21, 13, 510, 62, 44,
                BookUI.Cream, TextAlignmentOptions.Center, true, 32);

            RectTransform ribbon = BookUI.Rect("Episode ribbon", layout, new(445, 119), new(710, 54));
            BookUI.AnchorHorizontally(ribbon, Width, .5f, .5f);
            BookUI.Panel(ribbon, "Ribbon edge", 0, 0, 710, 54, BookUI.Wood);
            BookUI.Panel(ribbon, "Ribbon face", 3, 3, 704, 48, BookUI.Cream);
            BookUI.Text(ribbon, "Episode title", subtitle, 16, 2, 678, 50, 32, Walnut,
                TextAlignmentOptions.Center, true, 23);
            ComicButton(layout, backLabel, 57, 53, 180, 67, () => TurnPage(backAction));
            if (utilityAction != null)
            {
                var utility = ComicButton(layout, utilityLabel, 1363, 53, 180, 67, utilityAction);
                BookUI.AnchorHorizontally((RectTransform)utility.transform.parent, Width, 1, 1);
            }
        }

        private UnityEngine.UI.Button ComicButton(Transform parent, string label, float x, float y, float width,
            float height, Action action, bool primary = false)
        {
            RectTransform frame = BookUI.Rect(label + " trim", parent, new(x, y), new(width, height));
            BookUI.Panel(frame, "Button shadow", 0, 5, width, height, BookUI.Shadow);
            BookUI.Panel(frame, "Gold rim", 0, 0, width, height, Walnut);
            BookUI.Panel(frame, "Gold bevel", 3, 3, width - 6, height - 6, BookUI.Gold);
            var button = BookUI.Button(frame, label, 8, 7, width - 16, height - 16,
                primary ? BookUI.Hex(0x087B78) : BookUI.Hex(0x14625A), BookUI.Cream, () =>
                {
                    if (!transitioning) action();
                });
            // Put the visible trim inside the touch target as well.
            button.targetGraphic.raycastPadding = new Vector4(-8, -7, -8, -9);
            var text = button.GetComponentInChildren<TextMeshProUGUI>();
            text.fontSizeMax = primary ? 40 : 27;
            text.fontSizeMin = 19;
            return button;
        }

        private RectTransform ComicArtMask(Transform parent, string name, Rect bounds)
        {
            RectTransform frame = MenuFrame(parent, name + " frame", bounds.x, bounds.y, bounds.width, bounds.height);
            RectTransform mask = BookUI.Panel(frame, name + " mask", 14, 14, bounds.width - 28,
                bounds.height - 28, BookUI.Cream).rectTransform;
            mask.gameObject.AddComponent<UnityEngine.UI.Mask>().showMaskGraphic = false;
            return mask;
        }

        private BookArtMotion DrawComicPicture(Transform parent, string name, PageDefinition insect, Rect bounds)
        {
            RectTransform mask = ComicArtMask(parent, name, bounds);
            var art = BookUI.GraphicRect(name, mask, Vector2.zero, mask.sizeDelta)
                .gameObject.AddComponent<BookArtMotion>();
            Rect uv = FitChallengeArtwork(insectAtlas, insect.UVWindow, mask.rect.width, mask.rect.height);
            art.Initialize(insectAtlas, insect.animation, new Vector2(.53f, .51f), uv);
            return art;
        }

        private void DrawTrailScene(Transform parent, PageDefinition insect, Rect bounds)
        {
            if (trailScenes == null) trailScenes = Resources.Load<Texture2D>(AssetFolder + "ChallengeTrailScenes");
            RectTransform mask = ComicArtMask(parent, "Trail scene", bounds);
            BookUI.AnchorHorizontally((RectTransform)mask.parent, bounds.width, 0, 1);
            BookUI.AnchorHorizontally(mask, bounds.width, 0, 1);
            if (trailScenes == null)
            {
                var placeholder = BookUI.Panel(mask, "Scene placeholder", 0, 0, 1, 1, BookUI.Sage);
                BookUI.Fill(placeholder.rectTransform);
                return;
            }

            // Match each stop to the habitat its dialogue describes.
            int tile = insect.id switch
            {
                "ladybug" => 0,
                "dragonfly" or "damselfly" => 2,
                "ant" or "beetle" or "stag-beetle" or "dung-beetle" or "termite" or "earwig" or "jewel-beetle" => 3,
                "firefly" or "moth" => 4,
                "cicada" or "walking-stick" or "leaf-insect" or "aphid" or "hornet" or "leafcutter-ant" or "katydid" => 5,
                _ => 1
            };
            const float inset = .003f;
            Rect window = new(tile % 3 / 3f + inset, .5f - tile / 3 * .5f + inset,
                1f / 3 - inset * 2, .5f - inset * 2);
            var picture = BookUI.Picture(mask, "Habitat illustration", trailScenes, 0, 0, 1, 1);
            BookUI.Fill(picture.rectTransform);
            picture.gameObject.AddComponent<ViewportArtwork>().SetArtwork(window, tile == 0 ? .017f : float.PositiveInfinity);
        }

        private void ComicSpeech(Transform parent, string dialogue, Rect bounds, bool tailAbove = false)
        {
            ComicSpeechBubble.Create(parent, "Comic speech bubble", dialogue, bounds.position, bounds.size,
                tailAbove ? ComicSpeechTail.TopCenter : ComicSpeechTail.BottomLeft);
        }
        private static string ChallengeTitle(PageDefinition insect) =>
            insect.id == "ladybug" ? "Luna’s Garden" : insect.title;

        private void ChallengeHeader(string title, string backLabel)
        {
            RectTransform panel = MenuFrame(screen, "Header frame", 348, 26, 904, 103);
            BookUI.Text(panel, "Heading", title, 24, 9, 856, 83, 54, Walnut,
                TextAlignmentOptions.Center, true, 34);
            BookUI.Button(screen, backLabel, 55, 43, 230, 68, BookUI.Cream, Walnut,
                () => TurnPage(backAction));
        }

        private void ShowChallengeDifficulty()
        {
            ChallengeScreen("Insect Difficulty Screen", ShowMainMenu);
            storyAudio.PlayTheme(3);
            ChallengeHeader("Insect Challenge · Garden Trail", "Main Menu");
            BookUI.Button(screen, "Settings", 1315, 43, 230, 68, BookUI.Cream, Walnut, ShowSettings);
            if (insectAtlas == null)
            {
                BookUI.Text(screen, "Missing challenge art", "The insect pictures could not be loaded.",
                    285, 325, 1030, 120, 40, BookUI.White, TextAlignmentOptions.Center, true);
                return;
            }
            for (int difficulty = 0; difficulty < DifficultyNames.Length; difficulty++)
            {
                int tier = difficulty;
                int first = tier * PuzzlesPerDifficulty;
                int solved = 0;
                for (int i = first; i < first + PuzzlesPerDifficulty; i++)
                    if (ChallengeSolved(i)) solved++;
                bool unlocked = DifficultyUnlocked(tier);
                string detail = unlocked
                    ? $"{solved} of {PuzzlesPerDifficulty} stops completed"
                    : $"Complete {DifficultyNames[tier - 1]} to unlock";
                MenuCard(DifficultyNames[tier], detail, insectAtlas, ChallengePuzzles[first].UVWindow,
                    55 + 507 * tier, 218, 476, 585,
                    unlocked ? () => ShowChallengeList(tier) : null);
            }
        }

        private void ShowChallengeList(int difficulty)
        {
            if (!DifficultyUnlocked(difficulty)) return;
            ChallengeScreen("Insect Puzzle Select Screen", ShowChallengeDifficulty);
            ChallengeHeader($"{DifficultyNames[difficulty]} Garden Trail", "Difficulties");
            for (int slot = 0; slot < PuzzlesPerDifficulty; slot++)
            {
                int index = difficulty * PuzzlesPerDifficulty + slot;
                PageDefinition insect = ChallengePuzzles[index];
                float? best = progress.ChallengeBestTime(insect.id);
                bool available = ChallengeUnlocked(index);
                string detail = best.HasValue ? $"Best {FormatChallengeTime(Mathf.CeilToInt(best.Value))}"
                    : available ? $"{insect.PieceCount} pieces    {FormatChallengeTime(insect.replaySeconds)}"
                    : $"Complete stop {slot} to unlock";
                float x = 45 + slot % 5 * 304;
                float y = 159 + slot / 5 * 328;
                MenuCard(insect.title, detail, insectAtlas, insect.UVWindow, x, y,
                    284, 310, available ? () => StartChallenge(index) : null);
            }
        }

        private void StartChallenge(int index)
        {
            if (!ChallengeUnlocked(index)) return;
            ShowChallengeIntro(index);
        }

        private void ShowChallengeIntro(int index)
        {
            if (!ChallengeUnlocked(index)) return;
            PageDefinition insect = ChallengePuzzles[index];
            ChallengeScreen("Garden Trail Comic Intro", () => ShowChallengeList(index / PuzzlesPerDifficulty),
                illustrated: true);
            challengeIndex = index;
            CurrentPage = insect;
            illustration = insectAtlas;
            storyAudio.PlayTheme(3);
            int tier = index / PuzzlesPerDifficulty;
            DrawComicHeader(ChallengeTitle(insect), "Puzzles", "Settings", ShowSettings);

            RectTransform layout = WideScreenContent();
            RectTransform scenePanel = BookUI.Rect("Establishing comic panel", layout, new(110, 188), new(794, 522));
            BookUI.AnchorHorizontally(scenePanel, Width, 0, 1);
            DrawTrailScene(scenePanel, insect, new Rect(0, 0, 794, 522));
            RectTransform dialoguePanel = MenuFrame(layout, "Dialogue comic panel", 932, 188, 558, 522);
            BookUI.AnchorHorizontally(dialoguePanel, Width, 1, 1);
            var character = DrawComicPicture(dialoguePanel, "Insect portrait", insect, new Rect(108, 23, 342, 324));
            string line = index == 0 ? "Help me find my garden!" : ChallengeIntros[index];
            ComicSpeech(dialoguePanel, line, new Rect(29, 362, 500, 134), tailAbove: true);
            if (progress.Narration) narration.Speak(line);

            string details = $"{DifficultyNames[tier]} · Stop {index % PuzzlesPerDifficulty + 1} of {PuzzlesPerDifficulty}"
                + $"     •     {insect.PieceCount} pieces · {FormatChallengeTime(insect.replaySeconds)}";
            BookUI.Text(screen, "Puzzle details", details, 390, 712, 820, 47, 27, Walnut,
                TextAlignmentOptions.Center, true, 20);
            var start = ComicButton(screen, "START PUZZLE", 534, 771, 532, 87,
                () => TurnPage(() => BeginChallengePuzzle(index)), primary: true);
            StartCoroutine(RevealMenuElement(scenePanel, .10f));
            StartCoroutine(RevealMenuElement(dialoguePanel, .22f));
            StartCoroutine(RevealMenuElement((RectTransform)start.transform.parent, .38f));
            StartCoroutine(AnimateComicEntrance(character));
        }

        private IEnumerator AnimateComicEntrance(BookArtMotion art)
        {
            yield return new WaitForSecondsRealtime(.42f);
            yield return AnimatePayoff(art);
        }

        private void BeginChallengePuzzle(int index)
        {
            if (!ChallengeUnlocked(index)) return;
            ChallengeScreen("Insect Puzzle Screen", () => ShowChallengeList(index / PuzzlesPerDifficulty),
                illustrated: true);
            challengeIndex = index;
            CurrentPage = ChallengePuzzles[index];
            illustration = insectAtlas;
            Round = new PuzzleSession(CurrentPage.PieceCount, Array.Empty<int>(), CurrentPage.replaySeconds);
            shapes = JigsawGeometry.Create(CurrentPage.columns, CurrentPage.rows);
            peekUntil = 0;
            timeUp = null;

            DrawComicHeader(ChallengeTitle(CurrentPage), "Puzzles", "Pause", () => ShowAudioOverlay(true));
            Vector2 board = ActiveBoardOrigin;
            float side = ActiveBoardSide;
            MenuFrame(screen, "Puzzle frame", board.x - 14, board.y - 14, side + 28, side + 28);
            BookUI.Panel(screen, "Puzzle recess", board.x, board.y, side, side, BookUI.Paper, false);
            RectTransform tray = MenuFrame(screen, "Piece tray frame", 782, 189, 737, 596);
            BookUI.Text(tray, "Piece tray title", $"{CurrentPage.PieceCount} PIECES", 29, 16, 360, 56,
                32, Walnut, TextAlignmentOptions.Left, true);
            BookUI.Panel(tray, "Timer plaque rim", 494, 16, 210, 56, BookUI.Wood);
            BookUI.Panel(tray, "Timer plaque", 498, 20, 202, 48, BookUI.Cream);
            statusText = BookUI.Text(tray, "Countdown", "", 506, 17, 186, 55, 39, GardenGreen,
                TextAlignmentOptions.Center, true);
            BookUI.Panel(screen, "Instruction ribbon", 98, 806, 854, 60, BookUI.Wood);
            BookUI.Panel(screen, "Instruction paper", 102, 810, 846, 52, BookUI.Cream);
            challengeHint = BookUI.Text(screen, "Puzzle instruction", "Drag each piece to its matching spot.",
                118, 806, 814, 60, 30, Walnut, TextAlignmentOptions.Center, true, 23);
            peek = ComicButton(screen, "HINT", 1111, 798, 358, 75, Peek, primary: true);
            DrawPuzzle();
            RefreshStatus();

            if (index == 0 && !ChallengeSolved(index))
            {
                showingChallengeDemo = true;
                StartCoroutine(DemonstrateFirstPiece(Round));
            }
        }

        private IEnumerator DemonstrateFirstPiece(PuzzleSession session)
        {
            challengeHint.text = "Watch this piece snap into place.";
            while (Round == session && (transitioning || settings != null || paused || !focused))
                yield return null;
            if (Round != session) yield break;
            var piece = pieces[0];
            piece.transform.SetAsLastSibling();
            const float travelTime = .85f;
            for (float elapsed = 0; elapsed < travelTime;)
            {
                if (Round != session) yield break;
                if (settings == null && !paused && focused && !transitioning)
                {
                    float t = Mathf.SmoothStep(0, 1, elapsed / travelTime);
                    piece.Layout(Vector2.Lerp(trayPositions[0], TargetCenter(0), t),
                        Mathf.Lerp(traySide, ActiveBoardSide, t));
                    elapsed += Time.unscaledDeltaTime;
                }
                yield return null;
            }
            if (Round != session) yield break;
            if (session.TryPlace(0, 0))
            {
                PlacePiece(piece);
                storyAudio.Snap();
            }
            challengeHint.text = "Your turn! Drag each piece to its matching spot.";
            showingChallengeDemo = false;
        }

        private void CompleteChallenge()
        {
            int index = challengeIndex;
            PageDefinition insect = CurrentPage;
            float elapsed = Mathf.Max(0, insect.replaySeconds - Round.SecondsLeft);
            progress.SaveChallengeResult(insect.id, elapsed);
            int tierIndex = index / PuzzlesPerDifficulty;
            Action showTrail = () => ShowChallengeList(tierIndex);
            ChallengeScreen("Insect Reward Screen", showTrail, illustrated: true);
            DrawComicHeader(ChallengeTitle(insect), "Puzzles", "Settings", ShowSettings);

            RectTransform celebration = BookUI.Rect("Illustrated reward", screen, new(58, 204), new(764, 515));
            var art = DrawComicPicture(celebration, "Restored garden", insect, new Rect(0, 0, 764, 498));
            BookUI.Panel(celebration, "Victory ribbon outline", 65, 442, 634, 72, Walnut);
            BookUI.Panel(celebration, "Victory ribbon", 70, 446, 624, 64, BookUI.Gold);
            BookUI.Text(celebration, "Result title", "PUZZLE COMPLETE!", 86, 449, 592, 58, 38,
                GardenGreen, TextAlignmentOptions.Center, true, 26);

            storyAudio.Solved();
            StartCoroutine(AnimateComicEntrance(art));
            StartCoroutine(AnimateCelebration(celebration));
            int stars = elapsed <= insect.replaySeconds * .5f ? 3 : elapsed <= insect.replaySeconds * .75f ? 2 : 1;
            RectTransform journal = MenuFrame(screen, "Field Journal", 858, 204, 666, 515);
            for (int ring = 0; ring < 5; ring++)
            {
                float y = 55 + 95 * ring;
                BookUI.Panel(journal, "Journal binding", -13, y, 42, 17, Walnut);
                BookUI.Panel(journal, "Binding highlight", -9, y + 3, 31, 5, BookUI.Wood);
            }
            BookUI.Text(journal, "Field Journal label", "FIELD JOURNAL", 46, 23, 574, 55, 38,
                GardenGreen, TextAlignmentOptions.Center, true, 26);
            BookUI.Panel(journal, "Journal rule", 57, 79, 552, 3, BookUI.Wood, false);
            ComicSpeech(journal, ChallengeGoodbyes[index], new Rect(55, 99, 556, 105));
            if (progress.Narration) narration.Speak(ChallengeGoodbyes[index] + " " + insect.payoff);
            BookUI.Panel(journal, "Badge card", 49, 230, 200, 213, BookUI.Wood);
            var journalArt = BookUI.Picture(journal, "Field Journal insect badge", insectAtlas, 59, 240, 180, 153);
            journalArt.uvRect = FitChallengeArtwork(insectAtlas, insect.UVWindow, 180, 153);
            BookUI.Text(journal, "Insect name", insect.title, 55, 397, 188, 37, 25, Walnut,
                TextAlignmentOptions.Center, true, 17);
            BookUI.Text(journal, "Field Journal fact", insect.payoff, 275, 231, 334, 182, 34,
                Walnut, TextAlignmentOptions.Left, true, 23);
            BookUI.Panel(journal, "Score divider", 55, 460, 556, 3, BookUI.Wood, false);
            BookUI.Text(journal, "Result time and rating",
                $"{FormatChallengeTime(Mathf.CeilToInt(elapsed))}    ·    {stars} of 3 stars",
                55, 467, 556, 35, 27, GardenGreen, TextAlignmentOptions.Center, true, 20);

            bool finalPuzzle = index + 1 == ChallengePuzzles.Length;
            bool endsTier = (index + 1) % PuzzlesPerDifficulty == 0;
            string label = "NEXT STOP";
            if (finalPuzzle) label = "VIEW COLLECTION";
            else if (endsTier)
                label = $"CONTINUE TO {DifficultyNames[tierIndex + 1].ToUpperInvariant()}";
            ComicButton(screen, "Replay", 230, 770, 230, 81, () => TurnPage(() => StartChallenge(index)));
            var nextStop = ComicButton(screen, label, 498, 762, 604, 94,
                () => TurnPage(finalPuzzle ? ShowChallengeCollection : () => StartChallenge(index + 1)),
                primary: true);
            ComicButton(screen, "Trail Map", 1140, 770, 230, 81, () => TurnPage(showTrail));
            StartCoroutine(RevealMenuElement(celebration, .02f));
            StartCoroutine(RevealMenuElement(journal, .17f));
            StartCoroutine(RevealMenuElement((RectTransform)nextStop.transform.parent, .29f));
        }

        private IEnumerator AnimateCelebration(RectTransform panel)
        {
            yield return new WaitForSecondsRealtime(.32f);
            if (panel == null || !panel.gameObject.activeInHierarchy) yield break;
            var sparks = new UnityEngine.UI.Image[12];
            for (int i = 0; i < sparks.Length; i++)
                sparks[i] = BookUI.Panel(panel, "Victory sparkle", 0, 0, 15, 15, BookUI.Gold, false);
            const float duration = .9f;
            for (float elapsed = 0; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                if (panel == null || !panel.gameObject.activeInHierarchy) yield break;
                float t = elapsed / duration;
                for (int i = 0; i < sparks.Length; i++)
                {
                    float angle = i * Mathf.PI * 2 / sparks.Length;
                    float spread = Mathf.Lerp(.45f, 1f, t);
                    Vector2 center = new(382 + Mathf.Cos(angle) * 335 * spread,
                        235 + Mathf.Sin(angle) * 187 * spread);
                    sparks[i].rectTransform.anchoredPosition = new Vector2(center.x, -center.y);
                    sparks[i].rectTransform.localRotation = Quaternion.Euler(0, 0, 45 + 130 * t);
                    Color tint = i % 3 == 0 ? BookUI.Cream : BookUI.Gold;
                    tint.a = Mathf.Sin(t * Mathf.PI);
                    sparks[i].color = tint;
                }
                yield return null;
            }
            foreach (var spark in sparks)
                if (spark != null) Destroy(spark.gameObject);
        }

        private void ShowChallengeTimeout()
        {
            int index = challengeIndex;
            timeUp = BookUI.Rect("Challenge Timeout", screen, Vector2.zero, new(Width, Height));
            var scrim = BookUI.Panel(timeUp, "Timeout scrim", 0, 0, Width, Height,
                new Color(.03f, .12f, .10f, .75f), false);
            scrim.raycastTarget = true;
            RectTransform card = MenuFrame(timeUp, "Retry card", 411, 253, 778, 386);
            BookUI.Text(card, "Timeout title", "Time’s up!", 30, 42, 718, 79, 56,
                Walnut, TextAlignmentOptions.Center, true);
            BookUI.Text(card, "Retry message", "Ready for another try?", 30, 132, 718, 70, 35,
                Walnut, TextAlignmentOptions.Center);
            BookUI.Button(card, "Puzzle List", 58, 247, 312, 78, BookUI.Cream, Walnut,
                () => TurnPage(() => ShowChallengeList(index / PuzzlesPerDifficulty)));
            BookUI.Button(card, "Try Again", 407, 247, 312, 78, BookUI.Teal, BookUI.White,
                () => TurnPage(() => StartChallenge(index)));
        }

        private void ShowChallengeCollection()
        {
            collectionFilter = 0;
            ShowMyCollection(fromChallenge: true);
        }

        private void ShowMyCollection(bool fromChallenge = false)
        {
            collectionFromChallenge = fromChallenge;
            ChallengeScreen("My Insect Collection", fromChallenge ? ShowChallengeDifficulty : ShowMainMenu);
            ChallengeHeader("My Insect Collection", fromChallenge ? "Trail Map" : "Main Menu");
            RectTransform layout = WideScreenContent();
            var settingsButton = BookUI.Button(layout, "Settings", 1315, 43, 230, 68, BookUI.Cream, Walnut, ShowSettings);
            BookUI.AnchorHorizontally((RectTransform)settingsButton.transform, Width, 1, 1);
            int discovered = 0;
            foreach (var insect in ChallengePuzzles)
                if (progress.ChallengeBestTime(insect.id).HasValue) discovered++;
            TextMeshProUGUI collectionCount = BookUI.Text(layout, "Collection count",
                $"{discovered} / {ChallengePuzzles.Length} discovered", 1175, 138, 355, 51, 28,
                BookUI.White, TextAlignmentOptions.Center, true, 20);
            BookUI.AnchorHorizontally(collectionCount.rectTransform, Width, 1, 1);
            AddTextContrast(collectionCount);

            string[] filters = { "All", "Easy", "Medium", "Hard" };
            const float filterWidth = 164;
            const float filterGap = 16;
            float filterStart = (layout.rect.width - filters.Length * filterWidth - (filters.Length - 1) * filterGap) * .5f;
            for (int filter = 0; filter < filters.Length; filter++)
            {
                int selected = filter;
                BookUI.Button(layout, filters[filter], filterStart + filter * (filterWidth + filterGap), 138,
                    filterWidth, 51,
                    filter == collectionFilter ? BookUI.Teal : BookUI.Cream,
                    filter == collectionFilter ? BookUI.White : Walnut,
                    () => { collectionFilter = selected; ShowMyCollection(collectionFromChallenge); });
            }

            int first = collectionFilter == 0 ? 0 : (collectionFilter - 1) * PuzzlesPerDifficulty;
            int count = collectionFilter == 0 ? ChallengePuzzles.Length : PuzzlesPerDifficulty;
            const float gridInset = 29;
            const float gridGap = 13;
            float cardWidth = (layout.rect.width - gridInset * 2 - gridGap * 5) / 6;
            float cardHeight = 107;
            float portraitSize = cardHeight - 20;
            for (int slot = 0; slot < count; slot++)
            {
                int index = first + slot;
                PageDefinition insect = ChallengePuzzles[index];
                bool found = ChallengeSolved(index);
                float x = gridInset + slot % 6 * (cardWidth + gridGap);
                float y = 210 + slot / 6 * 115;
                RectTransform frame = MenuFrame(layout, "Collection entry " + insect.title,
                    x, y, cardWidth, cardHeight);
                var picture = BookUI.Picture(frame, "Insect portrait", insectAtlas,
                    10, 10, portraitSize, portraitSize);
                picture.uvRect = insect.UVWindow;
                if (!found) picture.color = new Color(.28f, .34f, .29f, .82f);
                BookUI.Text(frame, "Insect name", found ? insect.title : "Undiscovered",
                    portraitSize + 18, 12, cardWidth - portraitSize - 30, 36,
                    22, Walnut, TextAlignmentOptions.Left, true, 16);
                BookUI.Text(frame, "Insect fact or clue", found ? insect.payoff : "Solve its puzzle to find it.",
                    portraitSize + 18, 49, cardWidth - portraitSize - 30, 48,
                    17, found ? BookUI.Teal : BookUI.Body, TextAlignmentOptions.Left, false, 13);
                if (found)
                {
                    var hit = BookUI.Panel(frame, "Open field note", 0, 0, cardWidth, cardHeight, Color.clear);
                    hit.raycastTarget = true;
                    var button = hit.gameObject.AddComponent<UnityEngine.UI.Button>();
                    button.targetGraphic = hit;
                    button.onClick.AddListener(() => ShowCollectionEntry(index));
                }
            }
            const float hintWidth = 760;
            TextMeshProUGUI collectionHint = BookUI.Text(layout, "Collection hint",
                "Tap a discovered insect to open its field note.", (layout.rect.width - hintWidth) * .5f, 803, hintWidth, 45, 25,
                BookUI.White, TextAlignmentOptions.Center, false, 17);
            AddTextContrast(collectionHint);
        }

        private static void AddTextContrast(TextMeshProUGUI text)
        {
            var shadow = text.gameObject.AddComponent<UnityEngine.UI.Shadow>();
            shadow.effectColor = new Color(.16f, .10f, .06f, .88f);
            shadow.effectDistance = new Vector2(1.5f, -1.5f);
        }

        private void ShowCollectionEntry(int index)
        {
            if (collectionEntry != null) Destroy(collectionEntry.gameObject);
            PageDefinition insect = ChallengePuzzles[index];
            RectTransform layout = WideScreenContent();
            collectionEntry = BookUI.Rect("Field note overlay", layout, Vector2.zero, layout.rect.size);
            var scrim = BookUI.Panel(collectionEntry, "Field note scrim", 0, 0, layout.rect.width, Height,
                new Color(.04f, .14f, .13f, .75f));
            scrim.raycastTarget = true;
            float noteWidth = Mathf.Min(1040, layout.rect.width - 64);
            float noteX = (layout.rect.width - noteWidth) * .5f;
            RectTransform card = MenuFrame(collectionEntry, "Insect field note", noteX, 192, noteWidth, 516);
            var portrait = BookUI.Picture(card, "Field note illustration", insectAtlas, 30, 40, 330, 390);
            portrait.uvRect = insect.UVWindow;
            BookUI.Text(card, "Field note title", insect.title, 386, 49, 440, 72, 43, Walnut,
                TextAlignmentOptions.Left, true, 30);
            BookUI.Text(card, "Field note fact", insect.payoff, 386, 137, 440, 156, 31, BookUI.Body,
                TextAlignmentOptions.Left, false, 22);
            float? best = progress.ChallengeBestTime(insect.id);
            BookUI.Text(card, "Best puzzle time", best.HasValue
                    ? "Best time  " + FormatChallengeTime(Mathf.CeilToInt(best.Value)) : "Puzzle complete",
                386, 310, 440, 48, 25, BookUI.Teal, TextAlignmentOptions.Left, true, 18);
            BookUI.Button(card, "Read Fact Aloud", 386, 378, 205, 64, BookUI.Gold, Walnut,
                () => { narration.Speak(insect.payoff); storyAudio.Click(); });
            BookUI.Button(card, "Close", 617, 378, 205, 64, BookUI.Teal, BookUI.White,
                () => { narration.Stop(); Destroy(collectionEntry.gameObject); collectionEntry = null; storyAudio.Click(); });
        }
    }
}
