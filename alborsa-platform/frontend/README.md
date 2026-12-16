# Alborsa Flutter client

Flutter client for Android, iOS and Web.

## Local checks

```bash
flutter pub get
flutter analyze
flutter test
flutter build web --release --no-tree-shake-icons
```

## CI

The repository root contains workflows for building release APK artifacts and publishing the static Flutter Web client to GitHub Pages. The APK workflow currently produces unsigned release APKs. Production distribution requires a protected Android keystore configured through repository secrets.
