import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_screenutil/flutter_screenutil.dart';
import 'package:google_fonts/google_fonts.dart';

import 'core/services/logger_service.dart';
import 'core/services/permission_service.dart';
import 'features/game/presentation/screens/home_screen.dart';
import 'shared/theme/app_theme.dart';

void main() async {
  WidgetsFlutterBinding.ensureInitialized();

  // Initialize services
  await _initializeApp();

  runApp(
    const ProviderScope(
      child: BhootScopeApp(),
    ),
  );
}

Future<void> _initializeApp() async {
  // Set preferred orientations
  await SystemChrome.setPreferredOrientations([
    DeviceOrientation.portraitUp,
    DeviceOrientation.portraitDown,
  ]);

  // Initialize logger
  LoggerService.init();
  LoggerService.info('BhootScope app initializing...');

  // Request permissions
  await PermissionService.requestAllPermissions();

  LoggerService.info('BhootScope app initialized successfully');
}

class BhootScopeApp extends StatelessWidget {
  const BhootScopeApp({super.key});

  @override
  Widget build(BuildContext context) {
    return ScreenUtilInit(
      designSize: const Size(375, 812),
      minTextAdapt: true,
      splitScreenMode: true,
      builder: (context, child) {
        return MaterialApp(
          title: 'BhootScope',
          debugShowCheckedModeBanner: false,
          theme: AppTheme.darkTheme,
          home: child,
        );
      },
      child: const HomeScreen(),
    );
  }
}
