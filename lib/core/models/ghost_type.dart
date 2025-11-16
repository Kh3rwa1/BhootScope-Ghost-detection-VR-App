/// Defines the different types of ghosts with unique behaviors and detection patterns.
enum GhostType {
  poltergeist,
  spirit,
  wraith,
  demon,
  banshee,
  shade,
  yurei,
  oni,
}

/// Configuration data for each ghost type.
class GhostTypeData {
  final GhostType type;
  final String displayName;
  final double aggressionLevel; // 0-1
  final double movementSpeed; // units per second
  final double detectionRange; // meters
  final bool canPassThroughWalls;
  final bool emitsEMF;
  final bool showsOrbs;
  final bool causesTemperatureDrop;
  final bool canThrowObjects;
  final bool respondsToSpiritBox;
  final double huntingThreshold; // Sanity level to trigger hunting
  final String description;

  const GhostTypeData({
    required this.type,
    required this.displayName,
    required this.aggressionLevel,
    required this.movementSpeed,
    required this.detectionRange,
    required this.canPassThroughWalls,
    required this.emitsEMF,
    required this.showsOrbs,
    required this.causesTemperatureDrop,
    required this.canThrowObjects,
    required this.respondsToSpiritBox,
    required this.huntingThreshold,
    required this.description,
  });

  /// Gets default configuration for a specific ghost type.
  static GhostTypeData getDefaultData(GhostType type) {
    switch (type) {
      case GhostType.poltergeist:
        return const GhostTypeData(
          type: GhostType.poltergeist,
          displayName: 'Poltergeist',
          aggressionLevel: 0.8,
          movementSpeed: 2.5,
          detectionRange: 15.0,
          canPassThroughWalls: false,
          emitsEMF: true,
          showsOrbs: false,
          causesTemperatureDrop: false,
          canThrowObjects: true,
          respondsToSpiritBox: true,
          huntingThreshold: 0.5,
          description: 'Aggressive ghost known for throwing objects and causing chaos.',
        );

      case GhostType.spirit:
        return const GhostTypeData(
          type: GhostType.spirit,
          displayName: 'Spirit',
          aggressionLevel: 0.4,
          movementSpeed: 1.5,
          detectionRange: 10.0,
          canPassThroughWalls: false,
          emitsEMF: true,
          showsOrbs: true,
          causesTemperatureDrop: false,
          canThrowObjects: false,
          respondsToSpiritBox: true,
          huntingThreshold: 0.3,
          description: 'Common ghost that is relatively calm but leaves strong evidence.',
        );

      case GhostType.wraith:
        return const GhostTypeData(
          type: GhostType.wraith,
          displayName: 'Wraith',
          aggressionLevel: 0.6,
          movementSpeed: 2.0,
          detectionRange: 12.0,
          canPassThroughWalls: true,
          emitsEMF: true,
          showsOrbs: false,
          causesTemperatureDrop: true,
          canThrowObjects: false,
          respondsToSpiritBox: false,
          huntingThreshold: 0.4,
          description: 'Freezing entity that can pass through walls and cause extreme cold.',
        );

      case GhostType.demon:
        return const GhostTypeData(
          type: GhostType.demon,
          displayName: 'Demon',
          aggressionLevel: 0.95,
          movementSpeed: 3.0,
          detectionRange: 20.0,
          canPassThroughWalls: false,
          emitsEMF: true,
          showsOrbs: false,
          causesTemperatureDrop: false,
          canThrowObjects: true,
          respondsToSpiritBox: true,
          huntingThreshold: 0.7,
          description: 'Extremely dangerous entity with high aggression and frequent hunts.',
        );

      case GhostType.banshee:
        return const GhostTypeData(
          type: GhostType.banshee,
          displayName: 'Banshee',
          aggressionLevel: 0.5,
          movementSpeed: 1.8,
          detectionRange: 8.0,
          canPassThroughWalls: false,
          emitsEMF: true,
          showsOrbs: true,
          causesTemperatureDrop: false,
          canThrowObjects: true,
          respondsToSpiritBox: true,
          huntingThreshold: 0.4,
          description: 'Child-like ghost with playful behavior, attracted to music and toys.',
        );

      case GhostType.shade:
        return const GhostTypeData(
          type: GhostType.shade,
          displayName: 'Shade',
          aggressionLevel: 0.3,
          movementSpeed: 1.2,
          detectionRange: 6.0,
          canPassThroughWalls: true,
          emitsEMF: false,
          showsOrbs: true,
          causesTemperatureDrop: true,
          canThrowObjects: false,
          respondsToSpiritBox: false,
          huntingThreshold: 0.2,
          description: 'Shy shadow entity that avoids direct contact with players.',
        );

      case GhostType.yurei:
        return const GhostTypeData(
          type: GhostType.yurei,
          displayName: 'Yurei',
          aggressionLevel: 0.7,
          movementSpeed: 2.2,
          detectionRange: 10.0,
          canPassThroughWalls: false,
          emitsEMF: true,
          showsOrbs: true,
          causesTemperatureDrop: true,
          canThrowObjects: true,
          respondsToSpiritBox: true,
          huntingThreshold: 0.5,
          description: 'Territorial ghost that strongly defends its domain.',
        );

      case GhostType.oni:
        return const GhostTypeData(
          type: GhostType.oni,
          displayName: 'Oni',
          aggressionLevel: 0.85,
          movementSpeed: 2.8,
          detectionRange: 18.0,
          canPassThroughWalls: false,
          emitsEMF: true,
          showsOrbs: false,
          causesTemperatureDrop: false,
          canThrowObjects: true,
          respondsToSpiritBox: true,
          huntingThreshold: 0.6,
          description: 'Intelligent entity that adapts to player behavior patterns.',
        );
    }
  }

  /// Returns all ghost types
  static List<GhostTypeData> getAllGhostTypes() {
    return GhostType.values.map((type) => getDefaultData(type)).toList();
  }
}

/// Ghost AI states for behavior state machine.
enum GhostState {
  idle,
  wandering,
  investigating,
  hunting,
  fleeing,
  manifesting,
}

extension GhostStateExtension on GhostState {
  String get displayName {
    switch (this) {
      case GhostState.idle:
        return 'Idle';
      case GhostState.wandering:
        return 'Wandering';
      case GhostState.investigating:
        return 'Investigating';
      case GhostState.hunting:
        return 'Hunting';
      case GhostState.fleeing:
        return 'Fleeing';
      case GhostState.manifesting:
        return 'Manifesting';
    }
  }

  bool get isDangerous {
    return this == GhostState.hunting || this == GhostState.manifesting;
  }
}
