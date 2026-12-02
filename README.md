# Cartoon Insect Jigsaw Puzzle Game

A single-player educational jigsaw game for children ages 4–10, built with Unity for Android and iOS. Players read short illustrated stories and assemble the scene on each page. The last piece brings the picture to life and unlocks the next page.

The project builds on Group 5’s *Cartoon Insect Jigsaw Puzzle Game* finals paper. It carries the original fixed-orientation pieces, snap feedback, visual hints, and gradual difficulty into a mobile storybook. *The Secret Garden of Insects* preserves the original insect theme. Each book gives children opportunities to practice noticing shapes, colors, and patterns while exploring its own topic.

## Planned player experience

- **Animated launch.** The illustrated loading poster comes to life with a tail wag and a moving ladybug. A puzzle piece snaps into place and a page turn opens the library when it is ready.
- **Eight-book library.** Two rows of four illustrated covers let players open any book. A bookmark returns them to their saved page and puzzle progress.
- **Interactive stories.** Each page pairs a short passage with a touch-driven jigsaw. Solving the puzzle reveals a short scene animation and enables **Next**. Each book has themed background music. *The World of Dogs* is planned as a 20-page story about caring for a dog.
- **Timed Replay.** Story pages are untimed. Players can replay a completed puzzle against a countdown while keeping their story progress.

## Project status

This repository is the Unity starter for the game. The first playable milestone will connect the animated launch and library to two consecutive pages of *The Secret Garden of Insects*, beginning with a six-piece ladybug puzzle.

## Open the project

1. Install Unity Hub and Unity **6000.3.23f1**. The project uses the **Universal 2D** template.
2. Clone this repository, then add the cloned folder to Unity Hub and open it with that Editor version. Let Unity finish importing packages and assets.
3. Open `Assets/Scenes/SampleScene.unity` to inspect the starter in the Editor. For future device builds, add the appropriate Unity Build Support module. Android development also uses the Android SDK, NDK, and OpenJDK.

| Folder | Contents |
| --- | --- |
| `Assets/` | Scenes, project assets, and Unity `.meta` files |
| `Packages/` | Unity package manifest and lock file |
| `ProjectSettings/` | Shared Editor and player settings |

## Practices carried forward from Block Dodge

- Pin the Editor version and commit Unity metadata and package locks. Keep generated caches, device builds, and signing files outside version control.
- Load the library asynchronously and size controls within the device safe area. The opening animation follows loading readiness so players can get to the library promptly.
- Keep book content, puzzle rules, and device-local progress in separate components. Use stable book and page IDs so content edits can preserve bookmarks and completed puzzles.
- Record Editor, packaging, and device checks separately. Verify launch, puzzle placement, page unlocks, save and resume, and Timed Replay on physical devices as those features become playable.

Read the [Block Dodge architecture notes](https://github.com/Manuel00216/Block-Dodge/blob/8b154b520e2bce18ad88dc3da62c3183b267eab1/docs/ARCHITECTURE.md) and [testing records](https://github.com/Manuel00216/Block-Dodge/blob/8b154b520e2bce18ad88dc3da62c3183b267eab1/docs/TESTING.md).
