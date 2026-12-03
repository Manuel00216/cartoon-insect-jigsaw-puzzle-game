using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

namespace CartoonInsectJigsaw
{
    public sealed partial class StorybookApp : MonoBehaviour
    {
        private const float Width = 1600;
        private const float Height = 900;
        internal const float LaunchLoadingSeconds = 8f;
        private const string AssetFolder = "Storybook/";
        private RectTransform safeRoot;
        private RectTransform stage;
        private RectTransform screen;
        private RectTransform settings;
        private Rect lastSafeArea;
        private Vector2Int lastSize;
        private Texture2D covers;
        private BookCatalog catalog;
        private ProgressStore progress;
        private StorybookAudio storyAudio;
        private bool transitioning;
        private bool paused;
        private bool focused = true;

        internal BookDefinition CurrentBook { get; private set; }
        internal PageDefinition CurrentPage { get; private set; }
        internal PuzzleSession Round { get; private set; }
        internal string SaveKey { get; set; } = ProgressStore.ProductionKey;

        private void Awake()
        {
            var canvasObject = new GameObject("Storybook Canvas", typeof(RectTransform), typeof(Canvas),
                typeof(UnityEngine.UI.CanvasScaler), typeof(UnityEngine.UI.GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(Width, Height);
            scaler.matchWidthOrHeight = .5f;

            var backdrop = BookUI.Panel(canvasObject.transform, "Blue tabletop", 0, 0, Width, Height, BookUI.Sky, false);
            BookUI.Fill(backdrop.rectTransform);
            safeRoot = BookUI.Rect("Device safe area", canvasObject.transform, Vector2.zero, new(Width, Height));
            stage = BookUI.Rect("Storybook stage", safeRoot, Vector2.zero, new(Width, Height));
            stage.anchorMin = stage.anchorMax = stage.pivot = new Vector2(.5f, .5f);
            stage.anchoredPosition = Vector2.zero;
            FitSafeArea();

            if (EventSystem.current == null)
            {
                var input = new GameObject("Storybook Input", typeof(EventSystem), typeof(InputSystemUIInputModule));
                input.transform.SetParent(transform, false);
            }

            storyAudio = new StorybookAudio(gameObject);
        }

        private IEnumerator Start()
        {
            progress = new ProgressStore(SaveKey);
            storyAudio.Apply(progress);
            SetScreen("Loading Poster");
            var poster = Resources.Load<Texture2D>(AssetFolder + "LaunchPoster");
            if (poster == null)
            {
                ShowLoadError("The opening illustration could not be loaded.");
                yield break;
            }
            var animation = BookUI.Rect("Animated poster", screen, Vector2.zero, new(Width, Height))
                .gameObject.AddComponent<BookArtMotion>();
            animation.Initialize(poster, "poster");
            BookUI.Panel(screen, "Loading progress track", 497, 823, 603, 39, BookUI.Wood);
            var bar = BookUI.Panel(screen, "Loading progress fill", 499, 825, 1, 35, BookUI.Teal);

            yield return null;
            var bookData = Resources.LoadAsync<TextAsset>(AssetFolder + "Catalog");
            var coverData = Resources.LoadAsync<Texture2D>(AssetFolder + "BookCovers");
            float elapsed = 0;
            while (!bookData.isDone || !coverData.isDone || elapsed < LaunchLoadingSeconds)
            {
                elapsed += Time.unscaledDeltaTime;
                animation.SetFrame(elapsed);
                float percent = Mathf.Min((bookData.progress + coverData.progress) * .5f, elapsed / LaunchLoadingSeconds);
                bar.rectTransform.sizeDelta = new Vector2(Mathf.Max(1, 599 * percent), 35);
                yield return null;
            }

            try
            {
                if (bookData.asset is TextAsset json) catalog = JsonUtility.FromJson<BookCatalog>(json.text);
            }
            catch (ArgumentException)
            {
                ShowLoadError("Book information could not be read.");
                yield break;
            }

            covers = coverData.asset as Texture2D;
            if (catalog?.books == null || catalog.books.Length != 8 || covers == null)
            {
                ShowLoadError("The book library could not be loaded.");
                yield break;
            }

            yield return AnimateLaunchSnap(poster, animation, elapsed);
            TurnPage(ShowLibrary);
        }

        private IEnumerator AnimateLaunchSnap(Texture2D poster, BookArtMotion posterMotion, float elapsed)
        {
            PieceShape shape = JigsawGeometry.Create(3, 2)[1];
            var target = new Vector2(810, 573);
            const float side = 294;
            var slot = BookUI.GraphicRect("Launch piece recess", screen, Vector2.zero, Vector2.one)
                .gameObject.AddComponent<JigsawPieceView>();
            slot.Initialize(shape, null, new Color(.99f, .92f, .75f, .87f), BookUI.Wood, 0, null);
            slot.Layout(target, side);
            var piece = BookUI.GraphicRect("Launch piece", screen, Vector2.zero, Vector2.one)
                .gameObject.AddComponent<JigsawPieceView>();
            var artwork = new Rect((target.x - side * shape.Center.x) / Width,
                1 - (target.y + side * (1 - shape.Center.y)) / Height, side / Width, side / Height);
            piece.Initialize(shape, poster, BookUI.White, BookUI.Wood, 0, null, artwork);
            var start = target + new Vector2(151, -70);
            const float travel = .32f;
            for (float t = 0; t < travel; t += Time.unscaledDeltaTime)
            {
                float remaining = 1 - Mathf.Clamp01(t / travel);
                piece.Layout(Vector2.Lerp(target, start, remaining * remaining * remaining), side);
                posterMotion.SetFrame(elapsed + t);
                yield return null;
            }

            piece.Layout(target, side);
            storyAudio.Snap();
            yield return new WaitForSecondsRealtime(.10f);
        }

        private void Update()
        {
            if (lastSafeArea != Screen.safeArea || lastSize.x != Screen.width || lastSize.y != Screen.height)
                FitSafeArea();
            UpdateReader();
            if (!transitioning && Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            {
                if (settings != null) CloseSettings();
                else if (CurrentPage != null && Round?.Timed == true) ReturnToStory();
                else if (CurrentBook != null) ShowLibrary();
            }
        }

        private void FitSafeArea()
        {
            if (Screen.width <= 0 || Screen.height <= 0) return;
            lastSafeArea = Screen.safeArea;
            lastSize = new Vector2Int(Screen.width, Screen.height);
            safeRoot.anchorMin = new Vector2(lastSafeArea.xMin / Screen.width, lastSafeArea.yMin / Screen.height);
            safeRoot.anchorMax = new Vector2(lastSafeArea.xMax / Screen.width, lastSafeArea.yMax / Screen.height);
            safeRoot.offsetMin = safeRoot.offsetMax = Vector2.zero;
            stage.localScale = Vector3.one * CalculateStageScale(lastSafeArea, lastSize);
        }

        internal static float CalculateStageScale(Rect safeArea, Vector2Int screenSize)
        {
            if (screenSize.x <= 0 || screenSize.y <= 0 || safeArea.width <= 0 || safeArea.height <= 0)
                return 0;

            // Screen Space Overlay canvas coordinates are screen pixels divided by scaleFactor.
            // Compute the scaler's value directly so a resize cannot use the previous frame's ratio.
            float logWidth = Mathf.Log(screenSize.x / Width, 2);
            float logHeight = Mathf.Log(screenSize.y / Height, 2);
            float canvasScale = Mathf.Pow(2, (logWidth + logHeight) * .5f);
            return Mathf.Min(safeArea.width / Width, safeArea.height / Height) / canvasScale;
        }

        private void SetScreen(string name)
        {
            CancelDrag();
            CloseSettings(false);
            if (screen != null)
            {
                screen.gameObject.SetActive(false);
                Destroy(screen.gameObject);
            }
            screen = BookUI.Rect(name, stage, Vector2.zero, new(Width, Height));
            BookUI.Panel(screen, "Book cover shadow", 13, 22, 1574, 867, BookUI.Shadow);
            BookUI.Panel(screen, "Blue binding", 12, 12, 1576, 869, BookUI.Spine);
            BookUI.Panel(screen, "Page edges", 28, 27, 1544, 837, BookUI.Wood);
            BookUI.Panel(screen, "Paper", 31, 27, 1538, 824, BookUI.Paper);
        }

        private void ShowLibrary()
        {
            CurrentBook = null;
            CurrentPage = null;
            Round = null;
            SetScreen("Book Library Screen");
            BookUI.Text(screen, "Library title", "Book Library", 322, 41, 956, 73, 60,
                BookUI.Ink, TextAlignmentOptions.Center, true);
            BookUI.Button(screen, "Settings", 1388, 45, 154, 67, BookUI.Cream, BookUI.Ink, ShowSettings);
            BookUI.Panel(screen, "Library title underline", 691, 113, 218, 5, BookUI.Gold);
            storyAudio.PlayTheme(0);

            for (int index = 0; index < catalog.books.Length; index++)
            {
                BookDefinition book = catalog.books[index];
                float x = 52 + index % 4 * 377;
                float y = 136 + index / 4 * 345;
                BookUI.Panel(screen, book.id + " shadow", x, y + 6, 365, 325, BookUI.Shadow);
                var cover = Cover(screen, book, index, x, y, 365, 325);
                cover.raycastTarget = true;
                var button = cover.gameObject.AddComponent<UnityEngine.UI.Button>();
                button.targetGraphic = cover;
                button.onClick.AddListener(() => TurnPage(() => OpenBook(book)));
                if (progress.HasBookmark(book))
                {
                    var badge = BookUI.Panel(cover.transform, "Saved bookmark", 232, 284, 127, 34, BookUI.Teal);
                    BookUI.Text(badge.transform, "Saved", "Saved", 3, 0, 121, 34, 24, BookUI.White,
                        TextAlignmentOptions.Center, true, 18);
                }
            }
        }

        private UnityEngine.UI.RawImage Cover(Transform parent, BookDefinition book, int index, float x, float y, float w, float h)
        {
            float[] coverX = { 48, 451, 843, 1238 };
            float[] coverWidths = { 385, 376, 379, 384 };
            float top = index < 4 ? 166 : 531;
            var cover = BookUI.Picture(parent, "Cover " + book.id, covers, x, y, w, h);
            cover.uvRect = BookUI.AtlasUV(coverX[index % 4], top, coverWidths[index % 4], index < 4 ? 330 : 349, 1672, 941);
            return cover;
        }

        private void OpenBook(BookDefinition book)
        {
            CurrentBook = book;
            storyAudio.PlayTheme(book.musicKey);
            if (book.IsPlayable)
            {
                ShowReader(progress.ResumeIndex(book), false);
                return;
            }

            SetScreen("Book Preview Screen");
            int index = Array.IndexOf(catalog.books, book);
            Cover(screen, book, index, 142, 179, 520, 468);
            BookUI.Button(screen, "Library", 61, 49, 164, 67, BookUI.Cream, BookUI.Ink, () => TurnPage(ShowLibrary));
            BookUI.Text(screen, "Preview title", book.title, 746, 183, 736, 152, 62, BookUI.Ink,
                TextAlignmentOptions.BottomLeft, true);
            BookUI.Text(screen, "Preview description", book.description, 751, 354, 692, 140, 40, BookUI.Body,
                TextAlignmentOptions.TopLeft);
            BookUI.Text(screen, "Preview availability", "This story is coming soon.", 751, 524, 685, 72, 30, BookUI.Coral,
                TextAlignmentOptions.Left, true);
        }

        private void ShowLoadError(string message)
        {
            SetScreen("Loading Error");
            BookUI.Text(screen, "Loading error text", message, 220, 328, 1160, 92, 52, BookUI.Ink, TextAlignmentOptions.Center, true);
            BookUI.Button(screen, "Try Again", 660, 437, 280, 78, BookUI.Teal, BookUI.White, () => StartCoroutine(Start()));
        }

        private void TurnPage(Action action)
        {
            if (transitioning) return;
            storyAudio.Click();
            StartCoroutine(PageTurn(action));
        }

        private IEnumerator PageTurn(Action action)
        {
            transitioning = true;
            CancelDrag();
            var leaf = BookUI.Panel(stage, "Turning page", 0, 0, .1f, Height, BookUI.Cream, false);
            leaf.raycastTarget = true;
            const float half = .17f;
            for (float elapsed = 0; elapsed < half; elapsed += Time.unscaledDeltaTime)
            {
                float width = Width * Mathf.SmoothStep(0, 1, elapsed / half);
                BookUI.Place(leaf.rectTransform, new(Width - width, 0), new(width, Height));
                yield return null;
            }

            action();
            leaf.transform.SetAsLastSibling();
            for (float elapsed = 0; elapsed < half; elapsed += Time.unscaledDeltaTime)
            {
                float width = Width * Mathf.SmoothStep(1, 0, elapsed / half);
                BookUI.Place(leaf.rectTransform, new(0, 0), new(width, Height));
                yield return null;
            }
            leaf.gameObject.SetActive(false);
            Destroy(leaf.gameObject);
            transitioning = false;
        }

        private void ShowSettings()
        {
            if (settings != null || transitioning) return;
            CancelDrag();
            storyAudio.Click();
            settings = BookUI.Rect("Settings Overlay", stage, Vector2.zero, new(Width, Height));
            var scrim = BookUI.Panel(settings, "Settings scrim", 0, 0, Width, Height, new Color(.08f, .18f, .20f, .67f), false);
            scrim.raycastTarget = true;
            BookUI.Panel(settings, "Settings card", 510, 205, 580, 470, BookUI.Paper);
            BookUI.Text(settings, "Settings title", "Settings", 552, 235, 496, 76, 55, BookUI.Ink,
                TextAlignmentOptions.Center, true);
            UnityEngine.UI.Button music = null;
            UnityEngine.UI.Button effects = null;
            music = BookUI.Button(settings, MusicLabel(), 593, 333, 414, 70, BookUI.Cream, BookUI.Ink, () =>
            {
                progress.SetAudio(!progress.Music, progress.Effects);
                storyAudio.Apply(progress);
                music.GetComponentInChildren<TextMeshProUGUI>().text = MusicLabel();
                storyAudio.Click();
            });
            effects = BookUI.Button(settings, EffectsLabel(), 593, 419, 414, 70, BookUI.Cream, BookUI.Ink, () =>
            {
                progress.SetAudio(progress.Music, !progress.Effects);
                storyAudio.Apply(progress);
                effects.GetComponentInChildren<TextMeshProUGUI>().text = EffectsLabel();
                storyAudio.Click();
            });
            BookUI.Button(settings, "Done", 647, 544, 306, 75, BookUI.Teal, BookUI.White, () => CloseSettings());
        }

        private string MusicLabel() => progress.Music ? "Music: On" : "Music: Off";
        private string EffectsLabel() => progress.Effects ? "Sound Effects: On" : "Sound Effects: Off";

        private void CloseSettings(bool click = true)
        {
            if (settings == null) return;
            settings.gameObject.SetActive(false);
            Destroy(settings.gameObject);
            settings = null;
            if (click) storyAudio.Click();
        }

        private void OnApplicationPause(bool value)
        {
            paused = value;
            if (value) InterruptPlay();
        }

        private void OnApplicationFocus(bool value)
        {
            focused = value;
            if (!value) InterruptPlay();
        }

        private void InterruptPlay()
        {
            CancelDrag();
            progress?.Flush();
        }

        private void OnDestroy() => storyAudio?.Release();
    }
}
