# Cartoon Insect Jigsaw Puzzle Game

A landscape educational puzzle game for children ages 4-10, built with Unity. The mobile app display name is **Jigsaw Puzzle Game**. Players explore illustrated stories and insect challenges, solve touch-friendly jigsaws, and collect short learning facts.

[Download the Android game (v1.0.4)](https://drive.google.com/uc?export=download&id=1u-Gd_aC-oJ5qGT6DyyOikqIOQ3DqFgs9)

## About the game

The project adapts Group 5's *Cartoon Insect Jigsaw Puzzle Game* research paper into a mobile game. It preserves the paper's insect-jigsaw focus, fixed-orientation pieces, visual hints, snap feedback, and gradual challenge progression while adding storybooks and a field-note collection.

## Game modes

### Interactive Storybook Library

Choose from eight illustrated books. Each book contains 20 short story-and-puzzle stops presented as 20 two-page spreads (40 printed page numbers). Read a passage, assemble the picture, discover a themed lesson, then continue to the next spread. Story progress is saved on the device.

### Insect Challenge

Follow a garden trail of insect-themed puzzle stops. Difficulty progresses through Easy, Medium, and Hard, with character dialogue and puzzle rewards that introduce insects.

### My Insect Collection

Review discovered insects, read their field notes, and revisit facts unlocked by completing puzzles.

## Storybook collection

| Book | Learning theme |
| --- | --- |
| The World of Dogs | Dog behavior, care, and safe interactions |
| The Secret Garden of Insects | Garden insects, pollination, and life cycles |
| A Drop's Big Adventure | The water cycle and water conservation |
| The Little Seed's Journey | Seeds, germination, and plant growth |
| The Day the Park Got Clean | Waste reduction and caring for shared habitats |
| Friends of the Forest | Forest habitats, seasons, and respectful wildlife observation |
| A Night Under the Stars | The Moon, stars, planets, and safe stargazing |
| Busy Day at the Market | Counting, colors, grouping, and measurement |

## How to play

1. Choose a storybook or enter the Insect Challenge.
2. Read the short story or character prompt.
3. Drag each puzzle piece to its matching place.
4. Complete the picture to reveal the page's animation or learning fact.
5. Select **Next** to continue. Story pages are untimed; completed puzzles can be replayed with a timer.

## Platform status

| Platform | Status |
| --- | --- |
| Android | Downloadable build: [v1.0.4 from Google Drive](https://drive.google.com/uc?export=download&id=1u-Gd_aC-oJ5qGT6DyyOikqIOQ3DqFgs9) |
| iOS | Not released. The Unity project has iOS settings and native feedback support, but a signed iOS build and iPhone device testing have not been completed. |

The iOS version can be built with Unity Build Automation or on a Mac with Xcode. TestFlight is the planned beta distribution route before an App Store release.

## Open the Unity project

### Requirements

- Unity **6000.3.23f1**
- Unity Hub
- Android Build Support, including Android SDK, NDK, and OpenJDK, to build for Android

### Run in the Editor

1. Clone this repository.
2. Add the cloned project folder to Unity Hub and open it with Unity 6000.3.23f1.
3. Wait for package and asset import to finish.
4. Open `Assets/Scenes/Storybook.unity` and press Play.

### Build an Android debug APK

Run from the project root with the Unity CLI installed:

```powershell
unity build . --target Android --execute-method CartoonInsectJigsaw.Editor.AndroidBuild.Build --output ./Builds/Android/Cartoon-Insect-Jigsaw.apk --android-debug-key
```

The build uses the enabled scenes in Unity's Build Settings. Keep generated APKs outside source control.

## Verification

Run the focused Play Mode suite from the project root:

```powershell
unity test . --mode PlayMode --filter StorybookFlowTests
```

The suite covers story progression, puzzle placement and retry, saved progress, launch timing, and representative landscape safe-area layouts. Physical-device testing should also cover touch input, audio, pause/resume, and layout on multiple screen sizes.

## Project structure

| Path | Purpose |
| --- | --- |
| `Assets/Scenes/` | Main game scene |
| `Assets/Storybook/Scripts/` | Storybook, puzzle, menu, audio, and progress code |
| `Assets/Storybook/Resources/` | Runtime art and game resources |
| `Packages/` | Unity package manifest and lock file |
| `ProjectSettings/` | Unity Editor and player settings |

## License

No software license has been assigned yet. The game can be downloaded for personal play using the Android link above; reuse or redistribution of the source code and artwork is not licensed by this README.
