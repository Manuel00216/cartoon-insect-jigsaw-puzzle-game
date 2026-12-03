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
    public IEnumerator LibraryHasEightCoversAndOpensPreviewOrReader()
    {
        var library = GameObject.Find("Book Library Screen");
        var covers = library.GetComponentsInChildren<Button>().Where(item => item.name.StartsWith("Cover ")).ToArray();
        Assert.That(covers.Length, Is.EqualTo(8));
        Assert.That(covers.Select(item => item.GetComponent<RectTransform>().anchoredPosition.y)
            .GroupBy(y => y).Select(row => row.Count()), Is.EqualTo(new[] { 4, 4 }));
        Click("Cover dogs");
        yield return WaitFor("Book Preview Screen");
        Click("Library");
        yield return WaitFor("Book Library Screen");
        Click("Cover insects");
        yield return WaitFor("Story Reader Screen");
        Assert.That(app.CurrentPage.id, Is.EqualTo("lily-leaf"));
        Assert.That(app.Round.Timed, Is.False);
        Assert.That(GetButton("Next").interactable, Is.False);
        yield return null;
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
        yield return WaitFor("Book Library Screen");
        Assert.That(GameObject.Find("Saved bookmark"), Is.Not.Null);
        yield return OpenInsects();
        Assert.That(app.CurrentPage.id, Is.EqualTo("bea-flower"));
        Assert.That(app.Round.PlacedPieces(), Is.EqualTo(new[] { 1, 4 }));
        Assert.That(GameObject.Find("Piece 4").GetComponent<JigsawPieceView>().raycastTarget, Is.False);
        foreach (int id in new[] { 0, 2, 3, 5 }) Drop(id, id);
        Click("Finish Chapter");
        yield return WaitFor("Chapter Complete Screen");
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
        float deadline = Time.realtimeSinceStartup + 8;
        while ((GameObject.Find(name) == null || condition?.Invoke() == false || GameObject.Find("Turning page") != null)
            && Time.realtimeSinceStartup < deadline)
            yield return null;
        Assert.That(GameObject.Find(name), Is.Not.Null, name);
        if (condition != null) Assert.That(condition(), Is.True, name);
        Assert.That(GameObject.Find("Turning page"), Is.Null, name);
        yield return null;
    }

}
