using System;
using System.Collections;
using TMPro;
using UnityEngine;

namespace CartoonInsectJigsaw
{
    public sealed partial class StorybookApp
    {
        private static readonly Color GardenGreen = BookUI.Hex(0x083E39);
        private static readonly Color Walnut = BookUI.Hex(0x512C1E);
        private static readonly Rect InsectMenuArt = BookUI.AtlasUV(112, 265, 669, 396, 1672, 941);
        private static readonly Rect LibraryMenuArt = BookUI.AtlasUV(889, 265, 670, 396, 1672, 941);
        private Texture2D menuArt;
        private bool menuChoicePending;

        private void ShowMainMenu()
        {
            CurrentBook = null;
            CurrentPage = null;
            Round = null;
            menuChoicePending = false;
            SetScreen("Main Menu Screen", drawDefaultFrame: false);
            DrawGardenBackdrop();
            storyAudio.PlayTheme(0);

            RectTransform title = MenuFrame(screen, "Game title", 349, 27, 902, 183);
            BookUI.Text(title, "Title", "Cartoon Insect\nJigsaw Puzzle Game", 26, 10, 850, 162,
                60, Walnut, TextAlignmentOptions.Center, true, 44);
            BookUI.Button(screen, "Settings", 1330, 51, 211, 70, BookUI.Cream, Walnut, ShowSettings);

            if (insectAtlas == null) insectAtlas = ChallengePuzzles[0].LoadArtwork();
            RectTransform insects = MenuCard("Insect Challenge", "Solve timed puzzles",
                menuArt, InsectMenuArt, 53, 243, 480, 530, ShowChallengeDifficulty, animatePress: true);
            RectTransform library = MenuCard("Book Library", "Read and play",
                menuArt, LibraryMenuArt, 560, 243, 480, 530, ShowLibrary, animatePress: true);
            RectTransform collection = MenuCard("My Collection", "Discover insects and facts",
                insectAtlas, ChallengePuzzles[0].UVWindow, 1067, 243, 480, 530,
                () => { collectionFilter = 0; ShowMyCollection(); }, animatePress: true);
            RectTransform exitFrame = MenuFrame(screen, "Exit button frame", 650, 810, 300, 66);
            BookUI.Button(exitFrame, "Exit Game", 8, 7, 284, 52, Walnut, BookUI.Cream, ExitGame);

            StartCoroutine(RevealMenuElement(title, .04f));
            StartCoroutine(RevealMenuElement(insects, .13f));
            StartCoroutine(RevealMenuElement(library, .21f));
            StartCoroutine(RevealMenuElement(collection, .29f));
            StartCoroutine(RevealMenuElement(exitFrame, .37f));
        }

        private void ExitGame()
        {
            if (transitioning || settings != null || menuChoicePending) return;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void DrawGardenBackdrop()
        {
            if (menuArt == null) menuArt = Resources.Load<Texture2D>(AssetFolder + "MainMenuArt");
            backdrop.color = GardenGreen;
            if (menuArt == null) return;
            SetBackdropArt(menuArt, InsectMenuArt, new Color(.29f, .54f, .44f, .52f));
        }

        private RectTransform MenuFrame(Transform parent, string name, float x, float y, float width, float height)
        {
            RectTransform frame = BookUI.Rect(name, parent, new(x, y), new(width, height));
            var shadow = BookUI.Panel(frame, "Shadow", 0, 10, width, height, BookUI.Shadow);
            var edge = BookUI.Panel(frame, "Walnut frame", 0, 0, width, height, Walnut);
            var trim = BookUI.Panel(frame, "Gold trim", 7, 7, width - 14, height - 14, BookUI.Gold);
            var paper = BookUI.Panel(frame, "Parchment", 12, 12, width - 24, height - 24, BookUI.Paper);
            BookUI.AnchorHorizontally(shadow.rectTransform, width, 0, 1);
            BookUI.AnchorHorizontally(edge.rectTransform, width, 0, 1);
            BookUI.AnchorHorizontally(trim.rectTransform, width, 0, 1);
            BookUI.AnchorHorizontally(paper.rectTransform, width, 0, 1);
            return frame;
        }

        private RectTransform MenuCard(string title, string caption, Texture2D art, Rect uv,
            float x, float y, float width, float height, Action select, bool animatePress = false)
        {
            RectTransform card = MenuFrame(screen, title, x, y, width, height);
            float artHeight = height - 152;
            var image = BookUI.Picture(card, "Illustration", art, 15, 15, width - 30, artHeight);
            image.uvRect = art == null ? uv : BookUI.CropToAspect(uv, (width - 30) / artHeight * art.height / art.width);
            if (art == null) image.color = GardenGreen;
            BookUI.Panel(card, "Label plate", 12, height - 137, width - 24, 125, BookUI.Cream);
            BookUI.Text(card, "Card name", title, 22, height - 134, width - 44, 65,
                52, Walnut, TextAlignmentOptions.Center, true, 26);
            BookUI.Text(card, "Card detail", caption, 22, height - 72, width - 44, 51,
                28, BookUI.Body, TextAlignmentOptions.Center, false, 21);

            var hitArea = BookUI.Panel(card, "Button surface", 0, 0, width, height, Color.clear);
            hitArea.raycastTarget = true;
            var button = card.gameObject.AddComponent<UnityEngine.UI.Button>();
            button.targetGraphic = hitArea;
            if (select != null)
            {
                button.onClick.AddListener(() =>
                {
                    if (animatePress) SelectMainMenuCard(card, select);
                    else TurnPage(select);
                });
            }
            else
            {
                button.interactable = false;
                image.color = new Color(.62f, .62f, .62f);
            }
            return card;
        }

        private static IEnumerator RevealMenuElement(RectTransform element, float delay)
        {
            var fade = element.gameObject.AddComponent<CanvasGroup>();
            Vector2 final = element.anchoredPosition;
            fade.alpha = 0;
            fade.blocksRaycasts = false;
            element.anchoredPosition = final + Vector2.down * 20;
            yield return new WaitForSecondsRealtime(delay);

            const float duration = .33f;
            for (float elapsed = 0; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                if (element == null || !element.gameObject.activeInHierarchy) yield break;
                float t = Mathf.SmoothStep(0, 1, elapsed / duration);
                fade.alpha = t;
                element.anchoredPosition = final + Vector2.down * (20 * (1 - t));
                yield return null;
            }
            if (element == null || !element.gameObject.activeInHierarchy) yield break;
            element.anchoredPosition = final;
            fade.alpha = 1;
            fade.blocksRaycasts = true;
        }

        private void SelectMainMenuCard(RectTransform card, Action select)
        {
            if (menuChoicePending || transitioning || settings != null) return;
            menuChoicePending = true;
            StartCoroutine(PressMenuCard(card, select));
        }

        private IEnumerator PressMenuCard(RectTransform card, Action select)
        {
            Vector2 origin = card.anchoredPosition;
            Vector2 center = origin + new Vector2(card.rect.width, -card.rect.height) * .5f;
            const float duration = .16f;
            for (float elapsed = 0; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                if (card == null || !card.gameObject.activeInHierarchy) yield break;
                float scale = 1 - .035f * Mathf.Sin(Mathf.PI * elapsed / duration);
                card.localScale = new Vector3(scale, scale, 1);
                card.anchoredPosition = Vector2.Lerp(center, origin, scale);
                yield return null;
            }
            if (card == null || !card.gameObject.activeInHierarchy) yield break;
            card.localScale = Vector3.one;
            card.anchoredPosition = origin;
            menuChoicePending = false;
            TurnPage(select);
        }
    }
}
