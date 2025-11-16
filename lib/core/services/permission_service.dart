import 'package:permission_handler/permission_handler.dart';
import 'logger_service.dart';

/// Service for handling app permissions.
class PermissionService {
  /// Request all required permissions for the app.
  static Future<void> requestAllPermissions() async {
    LoggerService.info('Requesting permissions...');

    final permissions = <Permission>[
      Permission.camera,
      Permission.microphone,
      Permission.sensors,
      Permission.location,
      Permission.storage,
    ];

    for (final permission in permissions) {
      final status = await permission.request();
      LoggerService.info('${permission.toString()}: ${status.toString()}');

      if (status.isPermanentlyDenied) {
        LoggerService.warning(
          '${permission.toString()} permanently denied. Opening app settings.',
        );
        await openAppSettings();
      }
    }
  }

  /// Check if camera permission is granted.
  static Future<bool> isCameraGranted() async {
    return await Permission.camera.isGranted;
  }

  /// Check if microphone permission is granted.
  static Future<bool> isMicrophoneGranted() async {
    return await Permission.microphone.isGranted;
  }

  /// Check if sensors permission is granted.
  static Future<bool> areSensorsGranted() async {
    return await Permission.sensors.isGranted;
  }
}
