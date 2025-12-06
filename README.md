# KameGroove 3D

A rhythm-based fighting game built in Unity. Time your attacks to the beat to maximize damage and score!

## Features

- **Beat-synchronized combat** - Attack in time with the music for Perfect/Great/Good hits
- **Dynamic scoring system** - Earn points based on timing accuracy
- **Visual beat indicators** - On-screen pulses help you stay on rhythm
- **Smooth camera controls** - Orbit camera with right-click drag
- **Cel-shaded graphics** - Custom toon shader for stylized visuals

## Current Tracks

- **Stereo Madness** (Geometry Dash) - 160 BPM

## Project Structure

```
KameGroove3D/
├── Assets/
│   ├── Assets/
│   │   └── Scripts/
│   │       ├── core/                 # Core game systems
│   │       │   ├── BeatManager.cs    # Beat timing & synchronization
│   │       │   ├── HitQuality.cs     # Timing accuracy enum
│   │       │   └── GokuHITUI.cs      # HUD feedback (score, hit quality)
│   │       ├── Player/               # Player controls & combat
│   │       │   ├── PlayerController.cs       # Movement & animations
│   │       │   ├── PlayerRhythmFighter.cs    # Beat-synced attacks
│   │       │   └── HitFlash.cs              # Visual hit effects
│   │       ├── UI/                   # User interface
│   │       │   ├── BeatIndicatorUI.cs  # Visual beat pulse
│   │       │   └── UIManager.cs        # World-space feedback text
│   │       └── CameraFollow.cs       # Camera tracking & orbit
│   ├── MainMenu.cs                   # Main menu & song selection
│   └── jesusbleach/
│       └── GKCelShader.shader        # Custom cel-shading shader
├── .gitattributes                    # Force LF line endings
├── .gitignore                        # Exclude Unity generated files
└── README.md                         # This file
```

## Getting Started

### Prerequisites

- **Unity 2022.3 LTS** or newer
- **Input System Package** (com.unity.inputsystem)
- **TextMeshPro** (com.unity.textmeshpro)

### Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/GreenK03/KameGroove3D.git
   cd KameGroove3D
   ```

2. **Open in Unity Hub**
   - Add project from disk
   - Unity will automatically import packages and compile scripts

3. **Configure Input System**
   - Edit → Project Settings → Player
   - Active Input Handling → **Input System Package (New)**
   - Restart Unity if prompted

4. **Play the game**
   - Open `MainScene` (Assets/Scenes/MainScene.unity)
   - Press Play
   - Main Menu → Play → Select "Stereo Madness" → Press Space on beat

## How to Play

1. **Main Menu** - Click "Play" to enter song selection
2. **Song Select** - Choose a track (currently only Stereo Madness)
3. **Gameplay**
   - Press **Space** to attack on beat
   - Watch the **beat indicator** pulse at the bottom
   - **Good/Great/Perfect** feedback appears in top-left
   - **Score** increases based on timing accuracy
4. **Camera**
   - Right-click + drag to orbit around player
   - Camera auto-follows player movement

## Timing Windows

| Quality   | Window      | Points |
|-----------|-------------|--------|
| Perfect   | ±150ms      | 200    |
| Great     | ±250ms      | 100    |
| Good      | ±350ms      | 50     |
| Bad       | Outside     | 0      |

## Key Scripts

### BeatManager
- Controls beat timing at configurable BPM
- Fires `onBeat` UnityEvent for subscribers
- Evaluates input timing and returns HitQuality
- Optionally syncs and plays music

### PlayerRhythmFighter
- Reads Space input (new Input System)
- Calls BeatManager.EvaluateHit()
- Shows feedback via GokuHitUI
- Triggers attack animations for Good+ hits

### GokuHitUI
- Screen-space HUD canvas
- Displays hit quality text (Bad/Good/Great/Perfect)
- Updates score based on timing
- Auto-fades feedback text

### BeatIndicatorUI
- Subscribes to BeatManager.onBeat
- Pulses/flashes on each beat
- Visual cue to help player time inputs

## Controls

- **WASD** - Move player
- **Space** - Attack (rhythm-based)
- **Right Mouse + Drag** - Orbit camera
- **Esc** - Pause/Menu (to be implemented)

## Future Development

- Add more songs with varying BPMs
- Implement combo system
- Add enemy AI with rhythm patterns
- Health/damage system
- Level progression
- Additional attack types (special moves)
- Particle effects for perfect hits
- Sound effects for hits/misses
- Settings menu (volume, difficulty)
- Leaderboards/high scores

## Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit changes (`git commit -m 'Add AmazingFeature'`)
4. Push to branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Credits

- **Music**: Stereo Madness by ForeverBound (Geometry Dash)
- **Character Model**: Son Goku (Early) - Dragon Ball Online
- **Shader**: Custom GKCelShader (cel-shading/toon shader)

## Known Issues

- Beat indicator may not activate immediately after song selection (retry logic in place)
- Camera can clip through walls (needs collision detection)
- No pause menu yet

## Contact

Project Link: [https://github.com/GKnight03/KameGroove3D](https://github.com/GKnight03/KameGroove3D)

---

**Made with Unity Engine**
