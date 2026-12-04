using System;
using System.Collections;
using System.Linq;
using CartoonInsectJigsaw;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

public sealed class StorybookFlowTests
{
    private string key;
    private StorybookApp app;

    [UnitySetUp]
    public IEnumerator BeforeEach()
    {
        key = "storybook.audit." + Guid.NewGuid().ToString("N");
        app = new GameObject("Storybook audit host").AddComponent<StorybookApp>();
        app.SaveKey = key;
        yield return WaitFor("Main Menu Screen");
        Click("Book Library");
        yield return WaitFor("Book Library Screen");
    }

    [UnityTearDown]
    public IEnumerator AfterEach()
    {
        if (app != null)
        {
            UnityEngine.Object.Destroy(app.gameObject);
            yield return null;
        }
        PlayerPrefs.DeleteKey(key);
        PlayerPrefs.Save();
    }

    [UnityTest]
    public IEnumerator LibraryHasEightCoversAndOpensEachPlayableBook()
    {
        var library = GameObject.Find("Book Library Screen");
        var covers = library.GetComponentsInChildren<Button>().Where(item => item.name.StartsWith("Cover ")).ToArray();
        Assert.That(covers.Length, Is.EqualTo(8));
        Assert.That(covers.Select(item => item.GetComponent<RectTransform>().anchoredPosition.y)
            .GroupBy(y => y).Select(row => row.Count()), Is.EqualTo(new[] { 4, 4 }));
        Click("Cover dogs");
        yield return WaitFor("Story Reader Screen");
        Assert.That(app.CurrentBook.id, Is.EqualTo("dogs"));
        Assert.That(app.CurrentPage.id, Is.EqualTo("dogs-01-meet-milo"));
        Assert.That(app.CurrentBook.pages.Length, Is.EqualTo(20));
        Assert.That(GameObject.Find("Puzzle pieces"), Is.Not.Null);
        Assert.That(GameObject.Find("Piece 0").GetComponent<CanvasRenderer>(), Is.Not.Null);
        Click("Library");
        yield return WaitFor("Book Library Screen");
        Click("Cover water");
        yield return WaitFor("Story Reader Screen");
        Assert.That(app.CurrentBook.id, Is.EqualTo("water"));
        Assert.That(app.CurrentBook.pages.Length, Is.EqualTo(20));
        Assert.That(app.CurrentPage.id, Is.EqualTo("water-01-cloud"));
        Assert.That(GameObject.Find("Piece 0").GetComponent<CanvasRenderer>(), Is.Not.Null);
        Click("Library");
        yield return WaitFor("Book Library Screen");
        Click("Cover seed");
        yield return WaitFor("Story Reader Screen");
        Assert.That(app.CurrentBook.id, Is.EqualTo("seed"));
        Assert.That(app.CurrentBook.pages.Length, Is.EqualTo(20));
        Assert.That(app.CurrentPage.id, Is.EqualTo("seed-01-nori"));
        Click("Library");
        yield return WaitFor("Book Library Screen");
        Click("Cover park");
        yield return WaitFor("Story Reader Screen");
        Assert.That(app.CurrentBook.id, Is.EqualTo("park"));
        Assert.That(app.CurrentBook.pages.Length, Is.EqualTo(20));
        Assert.That(app.CurrentPage.id, Is.EqualTo("park-01-notice"));
        Assert.That(GameObject.Find("Piece 0").GetComponent<CanvasRenderer>(), Is.Not.Null);
        Click("Library");
        yield return WaitFor("Book Library Screen");
        Click("Cover forest");
        yield return WaitFor("Story Reader Screen");
        Assert.That(app.CurrentBook.id, Is.EqualTo("forest"));
        Assert.That(app.CurrentBook.pages.Length, Is.EqualTo(20));
        Assert.That(app.CurrentPage.id, Is.EqualTo("forest-01-arrival"));
        Assert.That(GameObject.Find("Piece 0").GetComponent<CanvasRenderer>(), Is.Not.Null);
        Click("Library");
        yield return WaitFor("Book Library Screen");
        Click("Cover stars");
        yield return WaitFor("Story Reader Screen");
        Assert.That(app.CurrentBook.id, Is.EqualTo("stars"));
        Assert.That(app.CurrentBook.pages.Length, Is.EqualTo(20));
        Assert.That(app.CurrentPage.id, Is.EqualTo("stars-01-sunset"));
        Assert.That(GameObject.Find("Piece 0").GetComponent<CanvasRenderer>(), Is.Not.Null);
        Click("Library");
        yield return WaitFor("Book Library Screen");
        Click("Cover market");
        yield return WaitFor("Story Reader Screen");
        Assert.That(app.CurrentBook.id, Is.EqualTo("market"));
        Assert.That(app.CurrentBook.pages.Length, Is.EqualTo(20));
        Assert.That(app.CurrentPage.id, Is.EqualTo("market-01-arrival"));
        Assert.That(GameObject.Find("Piece 0").GetComponent<CanvasRenderer>(), Is.Not.Null);
        Click("Library");
        yield return WaitFor("Book Library Screen");
        Click("Cover insects");
        yield return WaitFor("Story Reader Screen");
        Assert.That(app.CurrentPage.id, Is.EqualTo("lily-leaf"));
        Assert.That(app.Round.Timed, Is.False);
        Assert.That(GetButton("Next").interactable, Is.False);
        yield return null;
    }

    [Test]
    public void DogStoryHasTwentyDistinctIllustrationWindowsAndGradualPuzzleSizes()
    {
        TextAsset catalogAsset = Resources.Load<TextAsset>("Storybook/Catalog");
        Assert.That(catalogAsset, Is.Not.Null);
        BookCatalog catalog = JsonUtility.FromJson<BookCatalog>(catalogAsset.text);
        BookDefinition dogs = catalog.books.Single(book => book.id == "dogs");
        Assert.That(dogs.pages, Has.Length.EqualTo(20));
        var windows = dogs.pages.Select(page => page.UVWindow).ToArray();
        Assert.That(windows.Distinct().Count(), Is.EqualTo(20));
        Assert.That(dogs.pages.All(page => page.columns * page.rows == 6 || page.columns * page.rows == 8 || page.columns * page.rows == 12), Is.True);
        Assert.That(dogs.pages.Select(page => page.title).Distinct().Count(), Is.EqualTo(20));
        Texture2D atlas = Resources.Load<Texture2D>("Storybook/DogsStoryAtlas");
        Assert.That(atlas, Is.Not.Null);
        Assert.That(atlas.width, Is.EqualTo(atlas.height));
    }

    [Test]
    public void ForestStoryHasTwentyDistinctIllustrationsAndEscalatingPuzzleSizes()
    {
        TextAsset catalogAsset = Resources.Load<TextAsset>("Storybook/Catalog");
        Assert.That(catalogAsset, Is.Not.Null);
        BookCatalog catalog = JsonUtility.FromJson<BookCatalog>(catalogAsset.text);
        BookDefinition forest = catalog.books.Single(book => book.id == "forest");
        Assert.That(forest.pages, Has.Length.EqualTo(20));
        Assert.That(forest.pages[0].id, Is.EqualTo("forest-01-arrival"));
        Assert.That(forest.pages[19].id, Is.EqualTo("forest-20-farewell"));
        Assert.That(forest.pages.Select(page => page.UVWindow).Distinct().Count(), Is.EqualTo(20));
        Assert.That(forest.pages.All(page => page.columns * page.rows == 6 || page.columns * page.rows == 8 || page.columns * page.rows == 12), Is.True);
        Assert.That(forest.pages.All(page => !string.IsNullOrWhiteSpace(page.story) && !string.IsNullOrWhiteSpace(page.payoff)), Is.True);
        Texture2D atlas = Resources.Load<Texture2D>("Storybook/ForestFriendsAtlas");
        Assert.That(atlas, Is.Not.Null);
        Assert.That(Mathf.Abs(atlas.width / 5f - atlas.height / 4f), Is.LessThan(2));
    }

    [Test]
    public void StarStoryHasTwentyDistinctIllustrationsAndEscalatingPuzzleSizes()
    {
        TextAsset catalogAsset = Resources.Load<TextAsset>("Storybook/Catalog");
        Assert.That(catalogAsset, Is.Not.Null);
        BookCatalog catalog = JsonUtility.FromJson<BookCatalog>(catalogAsset.text);
        BookDefinition stars = catalog.books.Single(book => book.id == "stars");
        Assert.That(stars.pages, Has.Length.EqualTo(20));
        Assert.That(stars.pages[0].id, Is.EqualTo("stars-01-sunset"));
        Assert.That(stars.pages[19].id, Is.EqualTo("stars-20-goodnight-stars"));
        Assert.That(stars.pages.Select(page => page.UVWindow).Distinct().Count(), Is.EqualTo(20));
        Assert.That(stars.pages.All(page => page.columns * page.rows == 6 || page.columns * page.rows == 8 || page.columns * page.rows == 12), Is.True);
        Assert.That(stars.pages.All(page => !string.IsNullOrWhiteSpace(page.story) && !string.IsNullOrWhiteSpace(page.payoff)), Is.True);
        Texture2D atlas = Resources.Load<Texture2D>("Storybook/StarryNightAtlas");
        Assert.That(atlas, Is.Not.Null);
        Assert.That(Mathf.Abs(atlas.width / 5f - atlas.height / 4f), Is.LessThan(2));
    }

    [Test]
    public void MarketStoryHasTwentyDistinctIllustrationsAndEscalatingPuzzleSizes()
    {
        TextAsset catalogAsset = Resources.Load<TextAsset>("Storybook/Catalog");
        Assert.That(catalogAsset, Is.Not.Null);
        BookCatalog catalog = JsonUtility.FromJson<BookCatalog>(catalogAsset.text);
        BookDefinition market = catalog.books.Single(book => book.id == "market");
        Assert.That(market.pages, Has.Length.EqualTo(20));
        Assert.That(market.pages[0].id, Is.EqualTo("market-01-arrival"));
        Assert.That(market.pages[19].id, Is.EqualTo("market-20-return-market"));
        Assert.That(market.pages.Select(page => page.UVWindow).Distinct().Count(), Is.EqualTo(20));
        Assert.That(market.pages.All(page => page.columns * page.rows == 6 || page.columns * page.rows == 8 || page.columns * page.rows == 12), Is.True);
        Assert.That(market.pages.All(page => !string.IsNullOrWhiteSpace(page.story) && !string.IsNullOrWhiteSpace(page.payoff)), Is.True);
        Texture2D atlas = Resources.Load<Texture2D>("Storybook/MarketDayAtlas");
        Assert.That(atlas, Is.Not.Null);
        Assert.That(Mathf.Abs(atlas.width / 5f - atlas.height / 4f), Is.LessThan(2));
    }

    [Test]
    public void InsectStoryHasTwentyPagesWithTheOriginalProgressPreserved()
    {
        TextAsset catalogAsset = Resources.Load<TextAsset>("Storybook/Catalog");
        Assert.That(catalogAsset, Is.Not.Null);
        BookCatalog catalog = JsonUtility.FromJson<BookCatalog>(catalogAsset.text);
        BookDefinition insects = catalog.books.Single(book => book.id == "insects");
        Assert.That(insects.pages, Has.Length.EqualTo(20));
        Assert.That(insects.pages[0].id, Is.EqualTo("lily-leaf"));
        Assert.That(insects.pages[1].id, Is.EqualTo("bea-flower"));
        var newPages = insects.pages.Skip(2).ToArray();
        Assert.That(newPages.Select(page => page.UVWindow).Distinct().Count(), Is.EqualTo(18));
        Assert.That(insects.pages.All(page => page.columns * page.rows == 6 || page.columns * page.rows == 8 || page.columns * page.rows == 12), Is.True);
        Texture2D atlas = Resources.Load<Texture2D>("Storybook/InsectGardenAtlas");
        Assert.That(atlas, Is.Not.Null);
        Assert.That(Mathf.Abs(atlas.width / 5f - atlas.height / 4f), Is.LessThan(2));
        Assert.That(StorybookApp.LaunchLoadingSeconds, Is.EqualTo(8f));
    }

    [Test]
    public void WaterCycleStoryHasTwentyDistinctIllustrationsAndEscalatingPuzzleSizes()
    {
        TextAsset catalogAsset = Resources.Load<TextAsset>("Storybook/Catalog");
        Assert.That(catalogAsset, Is.Not.Null);
        BookCatalog catalog = JsonUtility.FromJson<BookCatalog>(catalogAsset.text);
        BookDefinition water = catalog.books.Single(book => book.id == "water");
        Assert.That(water.pages, Has.Length.EqualTo(20));
        Assert.That(water.pages[0].id, Is.EqualTo("water-01-cloud"));
        Assert.That(water.pages[19].id, Is.EqualTo("water-20-cycle-continues"));
        Assert.That(water.pages.Select(page => page.UVWindow).Distinct().Count(), Is.EqualTo(20));
        Assert.That(water.pages.All(page => page.columns * page.rows == 6 || page.columns * page.rows == 8 || page.columns * page.rows == 12), Is.True);
        Assert.That(water.pages.All(page => !string.IsNullOrWhiteSpace(page.story) && !string.IsNullOrWhiteSpace(page.payoff)), Is.True);
        Texture2D atlas = Resources.Load<Texture2D>("Storybook/WaterCycleAtlas");
        Assert.That(atlas, Is.Not.Null);
        Assert.That(Mathf.Abs(atlas.width / 5f - atlas.height / 4f), Is.LessThan(2));
    }

    [Test]
    public void SeedStoryHasTwentyDistinctIllustrationsAndEscalatingPuzzleSizes()
    {
        TextAsset catalogAsset = Resources.Load<TextAsset>("Storybook/Catalog");
        Assert.That(catalogAsset, Is.Not.Null);
        BookCatalog catalog = JsonUtility.FromJson<BookCatalog>(catalogAsset.text);
        BookDefinition seed = catalog.books.Single(book => book.id == "seed");
        Assert.That(seed.pages, Has.Length.EqualTo(20));
        Assert.That(seed.pages[0].id, Is.EqualTo("seed-01-nori"));
        Assert.That(seed.pages[19].id, Is.EqualTo("seed-20-new-beginnings"));
        Assert.That(seed.pages.Select(page => page.UVWindow).Distinct().Count(), Is.EqualTo(20));
        Assert.That(seed.pages.All(page => page.columns * page.rows == 6 || page.columns * page.rows == 8 || page.columns * page.rows == 12), Is.True);
        Assert.That(seed.pages.All(page => !string.IsNullOrWhiteSpace(page.story) && !string.IsNullOrWhiteSpace(page.payoff)), Is.True);
        Texture2D atlas = Resources.Load<Texture2D>("Storybook/SeedJourneyAtlas");
        Assert.That(atlas, Is.Not.Null);
        Assert.That(Mathf.Abs(atlas.width / 5f - atlas.height / 4f), Is.LessThan(2));
    }

    [Test]
    public void ParkStoryHasTwentyDistinctIllustrationsAndEscalatingPuzzleSizes()
    {
        TextAsset catalogAsset = Resources.Load<TextAsset>("Storybook/Catalog");
        Assert.That(catalogAsset, Is.Not.Null);
        BookCatalog catalog = JsonUtility.FromJson<BookCatalog>(catalogAsset.text);
        BookDefinition park = catalog.books.Single(book => book.id == "park");
        Assert.That(park.pages, Has.Length.EqualTo(20));
        Assert.That(park.pages[0].id, Is.EqualTo("park-01-notice"));
        Assert.That(park.pages[19].id, Is.EqualTo("park-20-tomorrow"));
        Assert.That(park.pages.Select(page => page.UVWindow).Distinct().Count(), Is.EqualTo(20));
        Assert.That(park.pages.All(page => page.columns * page.rows == 6 || page.columns * page.rows == 8 || page.columns * page.rows == 12), Is.True);
        Assert.That(park.pages.All(page => !string.IsNullOrWhiteSpace(page.story) && !string.IsNullOrWhiteSpace(page.payoff)), Is.True);
        Texture2D atlas = Resources.Load<Texture2D>("Storybook/ParkCleanupAtlas");
        Assert.That(atlas, Is.Not.Null);
        Assert.That(Mathf.Abs(atlas.width / 5f - atlas.height / 4f), Is.LessThan(2));
    }

    [UnityTest]
    public IEnumerator StoryRequiresCorrectDropsAndResumesTheExactSecondPage()
    {
        yield return OpenInsects();
        Drop(0, 1);
        Assert.That(app.Round.CountPlaced, Is.Zero);
        Assert.That(GameObject.Find("Piece 0").GetComponent<JigsawPieceView>().raycastTarget, Is.True);
        for (int id = 0; id < 6; id++) Drop(id, id);
        Assert.That(app.Round.Status, Is.EqualTo(PuzzleStatus.Solved));
        Assert.That(GetButton("Next").interactable, Is.True);
        Assert.That(GetButton("Timed Replay").interactable, Is.True);
        Click("Next");
        yield return WaitFor("Story Reader Screen", () => app.CurrentPage.id == "bea-flower");
        Drop(4, 4);
        Drop(1, 1);
        Assert.That(app.Round.PlacedPieces(), Is.EqualTo(new[] { 1, 4 }));

        UnityEngine.Object.Destroy(app.gameObject);
        yield return null;
        app = new GameObject("Reopened storybook").AddComponent<StorybookApp>();
        app.SaveKey = key;
        yield return WaitFor("Main Menu Screen");
        Click("Book Library");
        yield return WaitFor("Book Library Screen");
        Assert.That(GameObject.Find("Saved bookmark"), Is.Not.Null);
        yield return OpenInsects();
        Assert.That(app.CurrentPage.id, Is.EqualTo("bea-flower"));
        Assert.That(app.Round.PlacedPieces(), Is.EqualTo(new[] { 1, 4 }));
        Assert.That(GameObject.Find("Piece 4").GetComponent<JigsawPieceView>().raycastTarget, Is.False);
        Assert.That(GameObject.Find("Piece 4").GetComponent<CanvasRenderer>(), Is.Not.Null);
        foreach (int id in new[] { 0, 2, 3, 5 }) Drop(id, id);
        Click("Next");
        yield return WaitFor("Story Reader Screen", () => app.CurrentPage.id == "insects-bees");
        Assert.That(new ProgressStore(key).IsComplete(app.CurrentBook, app.CurrentBook.pages[1]), Is.True);
    }

    [UnityTest]
    public IEnumerator TimedReplayPausesRetriesAndKeepsTheSavedStory()
    {
        yield return OpenInsects();
        for (int id = 0; id < 6; id++) Drop(id, id);
        Click("Timed Replay");
        yield return WaitFor("Timed Replay Screen");
        Assert.That(app.Round.CountPlaced, Is.Zero);
        Assert.That(app.Round.SecondsLeft, Is.GreaterThan(118));
        Click("Settings");
        Assert.That(GameObject.Find("Settings Overlay"), Is.Not.Null);
        Click("Music: On");
        Click("Sound Effects: On");
        Assert.That(new ProgressStore(key).Music, Is.False);
        Assert.That(new ProgressStore(key).Effects, Is.False);
        float frozen = app.Round.SecondsLeft;
        yield return new WaitForSecondsRealtime(.2f);
        Assert.That(app.Round.SecondsLeft, Is.EqualTo(frozen));
        Click("Done");
        app.SendMessage("OnApplicationFocus", true);
        app.Round.AdvanceClock(app.Round.SecondsLeft - .04f);
        yield return WaitFor("Time Up Overlay");
        Assert.That(app.Round.Status, Is.EqualTo(PuzzleStatus.TimeExpired));
        Click("Try Again");
        yield return WaitFor("Timed Replay Screen", () => app.Round.Status == PuzzleStatus.Playing);
        Assert.That(app.Round.SecondsLeft, Is.GreaterThan(118));
        Drop(0, 0);
        Click("Back to Story");
        yield return WaitFor("Story Reader Screen");
        Assert.That(app.Round.Status, Is.EqualTo(PuzzleStatus.Solved));
        Assert.That(app.Round.CountPlaced, Is.EqualTo(6));
    }

    [UnityTest]
    public IEnumerator ChallengeDifficultiesUnlockAfterThePreviousTrailIsComplete()
    {
        Click("Main Menu");
        yield return WaitFor("Main Menu Screen");
        Click("Insect Challenge");
        yield return WaitFor("Insect Difficulty Screen");
        Assert.That(GetButton("Easy").interactable, Is.True);
        Assert.That(GetButton("Medium").interactable, Is.False);
        Assert.That(GetButton("Hard").interactable, Is.False);

        string[] easyIds =
        {
            "ladybug", "butterfly", "bumblebee", "ant", "dragonfly",
            "grasshopper", "firefly", "mantis", "beetle", "caterpillar"
        };
        var progress = new ProgressStore(key);
        foreach (string id in easyIds) progress.SaveChallengeResult(id, 10);

        yield return ReopenAtChallengeDifficulty();
        Assert.That(GetButton("Medium").interactable, Is.True);
        Assert.That(GetButton("Hard").interactable, Is.False);

        string[] mediumIds =
        {
            "honeybee", "moth", "cricket", "cicada", "damselfly",
            "walking-stick", "leaf-insect", "stag-beetle", "weevil", "dung-beetle"
        };
        foreach (string id in mediumIds) progress.SaveChallengeResult(id, 10);

        yield return ReopenAtChallengeDifficulty();
        Assert.That(GetButton("Hard").interactable, Is.True);
    }

    [TestCase(1920, 1080, 0, 0, 1920, 1080)]
    [TestCase(2532, 1170, 132, 0, 2268, 1170)]
    [TestCase(2400, 1080, 80, 0, 2240, 1080)]
    [TestCase(2732, 2048, 0, 80, 2732, 1888)]
    public void MobileStageFitsInsideRepresentativeSafeAreas(int width, int height, int x, int y, int safeWidth, int safeHeight)
    {
        var resolution = new Vector2Int(width, height);
        var safeArea = new Rect(x, y, safeWidth, safeHeight);
        float stageScale = StorybookApp.CalculateStageScale(safeArea, resolution);
        float canvasScale = Mathf.Sqrt((width / 1600f) * (height / 900f));
        Assert.That(stageScale, Is.GreaterThan(0));
        Assert.That(1600 * stageScale * canvasScale, Is.LessThanOrEqualTo(safeWidth + .01f));
        Assert.That(900 * stageScale * canvasScale, Is.LessThanOrEqualTo(safeHeight + .01f));
    }

    [Test]
    public void JigsawOutlinesCoverTheIllustrationWithNoGaps()
    {
        var random = new System.Random(18);
        foreach (var size in new[] { new Vector2Int(3, 2), new Vector2Int(4, 3), new Vector2Int(6, 4) })
        {
            PieceShape[] shapes = JigsawGeometry.Create(size.x, size.y);
            for (int i = 0; i < 750; i++)
            {
                var point = new Vector2((float)random.NextDouble(), (float)random.NextDouble());
                Assert.That(shapes.Count(item => item.Contains(point)), Is.EqualTo(1), $"Point {point} on {size}");
            }

            float meshArea = 0;
            foreach (PieceShape shape in shapes)
            for (int i = 0; i < shape.Triangles.Length; i += 3)
            {
                Vector2 a = shape.Outline[shape.Triangles[i]];
                Vector2 b = shape.Outline[shape.Triangles[i + 1]] - a;
                Vector2 c = shape.Outline[shape.Triangles[i + 2]] - a;
                meshArea += Mathf.Abs(b.x * c.y - b.y * c.x) * .5f;
            }
            Assert.That(meshArea, Is.EqualTo(1).Within(.0001), $"Triangulation area on {size}");
        }
    }

    private IEnumerator OpenInsects()
    {
        Click("Cover insects");
        yield return WaitFor("Story Reader Screen");
    }

    private IEnumerator ReopenAtChallengeDifficulty()
    {
        UnityEngine.Object.Destroy(app.gameObject);
        yield return null;
        app = new GameObject("Reopened challenge app").AddComponent<StorybookApp>();
        app.SaveKey = key;
        yield return WaitFor("Main Menu Screen");
        Click("Insect Challenge");
        yield return WaitFor("Insect Difficulty Screen");
    }

    private static Button GetButton(string name) => GameObject.Find(name)?.GetComponent<Button>();

    private static void Click(string name)
    {
        Button button = GetButton(name);
        Assert.That(button, Is.Not.Null, name);
        var pointer = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left };
        ExecuteEvents.Execute(button.gameObject, pointer, ExecuteEvents.pointerClickHandler);
    }

    private void Drop(int pieceId, int targetId)
    {
        Canvas.ForceUpdateCanvases();
        var piece = GameObject.Find("Piece " + pieceId).GetComponent<JigsawPieceView>();
        var board = GameObject.Find("Puzzle recess").GetComponent<RectTransform>();
        var local = JigsawGeometry.Create(app.CurrentPage.columns, app.CurrentPage.rows)[targetId].Center;
        Vector3 position = board.TransformPoint(local.x * board.rect.width, -local.y * board.rect.height - 14, 0);
        var pointer = new PointerEventData(EventSystem.current)
        {
            button = PointerEventData.InputButton.Left,
            pointerId = 7,
            position = RectTransformUtility.WorldToScreenPoint(null, piece.rectTransform.TransformPoint(piece.rectTransform.rect.center))
        };
        ExecuteEvents.Execute(piece.gameObject, pointer, ExecuteEvents.beginDragHandler);
        pointer.position = RectTransformUtility.WorldToScreenPoint(null, position);
        ExecuteEvents.Execute(piece.gameObject, pointer, ExecuteEvents.dragHandler);
        ExecuteEvents.Execute(piece.gameObject, pointer, ExecuteEvents.endDragHandler);
    }

    private static IEnumerator WaitFor(string name, Func<bool> condition = null)
    {
        float deadline = Time.realtimeSinceStartup + 20;
        while ((GameObject.Find(name) == null || condition?.Invoke() == false ||
                GameObject.Find("Turning page") != null || GameObject.Find("Turning page leaf") != null)
            && Time.realtimeSinceStartup < deadline)
            yield return null;
        Assert.That(GameObject.Find(name), Is.Not.Null, name);
        if (condition != null) Assert.That(condition(), Is.True, name);
        Assert.That(GameObject.Find("Turning page"), Is.Null, name);
        Assert.That(GameObject.Find("Turning page leaf"), Is.Null, name);
        yield return null;
    }

}
