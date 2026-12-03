# Cartoon Insect Jigsaw Puzzle Game

A single-player educational jigsaw game for children ages 4–10, built with Unity for Android and iOS. Players read short illustrated stories and assemble the scene on each page. The last piece brings the picture to life and unlocks the next page.

The project builds on Group 5’s *Cartoon Insect Jigsaw Puzzle Game* finals paper. It carries the original fixed-orientation pieces, snap feedback, visual hints, and gradual difficulty into a mobile storybook. *The Secret Garden of Insects* preserves the original insect theme. Each book gives children opportunities to practice noticing shapes, colors, and patterns while exploring its own topic.

## Planned player experience

- **Animated launch.** The illustrated loading poster comes to life with a tail wag and a moving ladybug. A puzzle piece snaps into place and a page turn opens the library when it is ready.
- **Eight-book library.** Two rows of four illustrated covers let players open any book. A bookmark returns them to their saved page and puzzle progress.
- **Interactive stories.** Each page pairs a short passage with a touch-driven jigsaw. Solving the puzzle reveals a short scene animation and enables **Next**. Each book has themed background music. *The World of Dogs* is planned as a 20-page story about caring for a dog.
- **Timed Replay.** Story pages are untimed. Players can replay a completed puzzle against a countdown while keeping their story progress.

## Project status

Phase 1 contains the animated launch, eight-cover library, and the first two playable pages of *The Secret Garden of Insects*. Both pages have six-piece puzzles, illustrations, scene animations, and a book soundtrack. The device keeps bookmarks and placed pieces, and completed pages can be retried with Timed Replay.

Phase 2 makes *The World of Dogs* playable as a complete 20-page story. Each page has its own illustrated puzzle scene, a short story passage, and a dog-care lesson. The puzzle grows gradually from six to twelve pieces. Its ending and page progress are saved like the insect book; its soundtrack and Timed Replay settings are book-specific. The other six covers remain previews.

## Open the project

1. Install Unity Hub and Unity **6000.3.23f1**. The project uses the **Universal 2D** template.
2. Clone this repository, then add the cloned folder to Unity Hub and open it with that Editor version. Let Unity finish importing packages and assets.
3. Open `Assets/Scenes/Storybook.unity` and press Play. For future device builds, add the appropriate Unity Build Support module. Android development also uses the Android SDK, NDK, and OpenJDK.

| Folder | Contents |
| --- | --- |
| `Assets/` | Scenes, project assets, and Unity `.meta` files |
| `Packages/` | Unity package manifest and lock file |
| `ProjectSettings/` | Shared Editor and player settings |

## Phase 1 verification

Run the targeted Unity Play Mode suite from the repository root.

```powershell
unity test . --mode PlayMode --filter StorybookFlowTests
```

The suite checks library routing into both playable books, all 20 dog-story entries and illustration windows, correct and incorrect drops, page unlocks, piece placement after reopening, time expiry and retry, and geometry coverage for six-, twelve-, and twenty-four-piece cuts.

With Android Build Support installed, create a debug-signed APK from a clean checkout.

```powershell
unity build . --target Android --execute-method CartoonInsectJigsaw.Editor.AndroidBuild.Build --output ./Builds/Android/Cartoon-Insect-Jigsaw.apk --android-debug-key
```

The platform build uses the enabled scene list. The resulting APK stays outside source control.

## Practices carried forward from Block Dodge

- Pin the Editor version and commit Unity metadata and package locks. Keep generated caches, device builds, and signing files outside version control.
- Load the library asynchronously and size controls within the device safe area. The opening animation follows loading readiness so players can get to the library promptly.
- Keep book content, puzzle rules, and device-local progress in separate components. Use stable book and page IDs so content edits can preserve bookmarks and completed puzzles.
- Record Editor, packaging, and device checks separately. Verify launch, puzzle placement, page unlocks, save and resume, and Timed Replay on physical devices as those features become playable.

Read the [Block Dodge architecture notes](https://github.com/Manuel00216/Block-Dodge/blob/8b154b520e2bce18ad88dc3da62c3183b267eab1/docs/ARCHITECTURE.md) and [testing records](https://github.com/Manuel00216/Block-Dodge/blob/8b154b520e2bce18ad88dc3da62c3183b267eab1/docs/TESTING.md).
