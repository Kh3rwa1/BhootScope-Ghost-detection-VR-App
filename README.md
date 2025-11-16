# BhootScope - Mobile AR Ghost Detection App

[![Flutter](https://img.shields.io/badge/Flutter-3.0+-02569B?logo=flutter)](https://flutter.dev)
[![Dart](https://img.shields.io/badge/Dart-3.0+-0175C2?logo=dart)](https://dart.dev)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![Platform](https://img.shields.io/badge/Platform-iOS%20%7C%20Android-green.svg)](https://flutter.dev)

A production-ready mobile AR ghost detection and paranormal investigation app built with Flutter. Experience immersive ghost hunting using your phone's camera, sensors, and AR capabilities.

> **Note**: This is the Flutter mobile version. For the Unity VR version, see the `main` branch.

## Features

### Core Gameplay
- **AR Camera Detection**: Use your phone's camera to detect paranormal activity
- **Real-time Sensor Integration**: Leverages accelerometer, gyroscope, and magnetometer
- **Ghost Detection Devices**: EMF meter, thermal camera, spirit box, UV light
- **8 Ghost Types**: Each with unique behaviors and detection patterns
- **Evidence Collection**: Gather proof to identify ghost types
- **Sanity System**: Player sanity affects ghost behavior

### Technical Highlights
- **AR Integration**: ARCore (Android) / ARKit (iOS)
- **Real-time Detection**: Uses device sensors
- **Spatial Audio**: 3D audio with atmospheric soundscapes
- **State Management**: Riverpod
- **Secure Storage**: Encrypted local data
- **Offline First**: Works without internet
- **60 FPS Target**: Smooth performance

## Quick Start

### For Users

Download from App Store or Google Play (coming soon)

### For Developers

```bash
# Clone and checkout Flutter branch
git clone https://github.com/Kh3rwa1/BhootScope-Ghost-detection-VR-App.git
cd BhootScope-Ghost-detection-VR-App
git checkout flutter/mobile-app

# Install dependencies
flutter pub get

# Run
flutter run
```

## Project Structure

```
lib/
├── core/                   # Core functionality
│   ├── models/            # Data models
│   ├── services/          # Services
│   └── utils/             # Utilities
├── features/              # Feature modules
│   ├── detection/         # Detection features
│   ├── ghost/             # Ghost management
│   ├── game/              # Game logic
│   └── settings/          # Settings
├── shared/                # Shared components
│   ├── widgets/           # Reusable widgets
│   └── theme/             # Theme
└── main.dart              # Entry point
```

## Ghost Types

1. **Poltergeist** - Aggressive, high EMF
2. **Spirit** - Common, calm
3. **Wraith** - Passes through walls
4. **Demon** - Extremely dangerous
5. **Banshee** - Playful, musical
6. **Shade** - Shy, avoids contact
7. **Yurei** - Territorial
8. **Oni** - Intelligent, adaptive

## Detection Equipment

- **EMF Meter**: 5-level electromagnetic detection
- **Thermal Camera**: Temperature visualization
- **Spirit Box**: Audio communication
- **UV Light**: Reveals evidence

## Development

```bash
# Run tests
flutter test

# Build APK
flutter build apk --release

# Build iOS
flutter build ios --release
```

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md)

## License

MIT License - see [LICENSE](LICENSE)

## Support

- **Issues**: [GitHub](https://github.com/Kh3rwa1/BhootScope-Ghost-detection-VR-App/issues)
- **Discord**: [Community](https://discord.gg/bhootscope)
- **Email**: support@bhootscope.com

---

Made with ❤️ for mobile ghost hunters
