import 'package:flutter/material.dart';
import 'package:flutter_animate/flutter_animate.dart';

/// Main home screen with navigation to all features.
class HomeScreen extends StatelessWidget {
  const HomeScreen({super.key});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      body: Container(
        decoration: const BoxDecoration(
          gradient: LinearGradient(
            begin: Alignment.topCenter,
            end: Alignment.bottomCenter,
            colors: [
              Color(0xFF0F0F0F),
              Color(0xFF1A1A2E),
            ],
          ),
        ),
        child: SafeArea(
          child: Column(
            children: [
              const SizedBox(height: 40),
              // Title
              Text(
                'BhootScope',
                style: Theme.of(context).textTheme.displayLarge,
              ).animate().fadeIn(duration: 600.ms).slideY(
                    begin: -0.3,
                    end: 0,
                  ),
              const SizedBox(height: 8),
              Text(
                'Ghost Detection System',
                style: Theme.of(context).textTheme.bodyLarge,
              ).animate(delay: 200.ms).fadeIn(),
              const SizedBox(height: 60),

              // Menu Options
              Expanded(
                child: ListView(
                  padding: const EdgeInsets.symmetric(horizontal: 24),
                  children: [
                    _MenuCard(
                      title: 'Start Investigation',
                      subtitle: 'Begin ghost hunting with AR camera',
                      icon: Icons.camera_alt,
                      gradient: const LinearGradient(
                        colors: [Color(0xFFFF5252), Color(0xFFFF1744)],
                      ),
                      onTap: () {
                        Navigator.push(
                          context,
                          MaterialPageRoute(
                            builder: (_) => const Placeholder(),
                          ),
                        );
                      },
                    ).animate(delay: 300.ms).fadeIn().slideX(),
                    const SizedBox(height: 16),

                    _MenuCard(
                      title: 'Ghost Encyclopedia',
                      subtitle: 'Learn about ghost types',
                      icon: Icons.book,
                      gradient: const LinearGradient(
                        colors: [Color(0xFF448AFF), Color(0xFF2979FF)],
                      ),
                      onTap: () {
                        Navigator.push(
                          context,
                          MaterialPageRoute(
                            builder: (_) => const Placeholder(),
                          ),
                        );
                      },
                    ).animate(delay: 400.ms).fadeIn().slideX(),
                    const SizedBox(height: 16),

                    _MenuCard(
                      title: 'Evidence Log',
                      subtitle: 'Review collected evidence',
                      icon: Icons.folder_open,
                      gradient: const LinearGradient(
                        colors: [Color(0xFF00E676), Color(0xFF00C853)],
                      ),
                      onTap: () {
                        Navigator.push(
                          context,
                          MaterialPageRoute(
                            builder: (_) => const Placeholder(),
                          ),
                        );
                      },
                    ).animate(delay: 500.ms).fadeIn().slideX(),
                    const SizedBox(height: 16),

                    _MenuCard(
                      title: 'Settings',
                      subtitle: 'Configure app preferences',
                      icon: Icons.settings,
                      gradient: const LinearGradient(
                        colors: [Color(0xFF9C27B0), Color(0xFF7B1FA2)],
                      ),
                      onTap: () {
                        Navigator.push(
                          context,
                          MaterialPageRoute(
                            builder: (_) => const Placeholder(),
                          ),
                        );
                      },
                    ).animate(delay: 600.ms).fadeIn().slideX(),
                  ],
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }
}

class _MenuCard extends StatelessWidget {
  final String title;
  final String subtitle;
  final IconData icon;
  final Gradient gradient;
  final VoidCallback onTap;

  const _MenuCard({
    required this.title,
    required this.subtitle,
    required this.icon,
    required this.gradient,
    required this.onTap,
  });

  @override
  Widget build(BuildContext context) {
    return GestureDetector(
      onTap: onTap,
      child: Container(
        height: 120,
        decoration: BoxDecoration(
          gradient: gradient,
          borderRadius: BorderRadius.circular(16),
          boxShadow: [
            BoxShadow(
              color: Colors.black.withOpacity(0.3),
              blurRadius: 10,
              offset: const Offset(0, 4),
            ),
          ],
        ),
        child: Padding(
          padding: const EdgeInsets.all(20),
          child: Row(
            children: [
              Container(
                width: 60,
                height: 60,
                decoration: BoxDecoration(
                  color: Colors.white.withOpacity(0.2),
                  borderRadius: BorderRadius.circular(12),
                ),
                child: Icon(
                  icon,
                  size: 32,
                  color: Colors.white,
                ),
              ),
              const SizedBox(width: 20),
              Expanded(
                child: Column(
                  mainAxisAlignment: MainAxisAlignment.center,
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text(
                      title,
                      style: const TextStyle(
                        fontSize: 20,
                        fontWeight: FontWeight.bold,
                        color: Colors.white,
                      ),
                    ),
                    const SizedBox(height: 4),
                    Text(
                      subtitle,
                      style: TextStyle(
                        fontSize: 14,
                        color: Colors.white.withOpacity(0.9),
                      ),
                    ),
                  ],
                ),
              ),
              const Icon(
                Icons.arrow_forward_ios,
                color: Colors.white,
                size: 20,
              ),
            ],
          ),
        ),
      ),
    );
  }
}
