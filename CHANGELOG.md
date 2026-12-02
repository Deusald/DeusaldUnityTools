# Changelog

All notable changes to Deusald Unity Tools. Every module package shares the version of the release.

The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and the project uses
[Semantic Versioning](https://semver.org/). Add changes under **Unreleased** as they land. On release, rename that
section to the version and date: the release workflow uses the section as the GitHub release notes and refuses to
release a version without one.

## [Unreleased]

## [4.4.0] - 2026-12-02

### Added

- **Inspector** (`com.deusald.deusaldunitytools.inspector`): enum fields with 16 or more values are drawn as a
  searchable dropdown in every inspector, with no attribute needed; smaller enums and `[Flags]` enums keep Unity's
  standard fields.

## [4.3.0] - 2026-12-01

### Added

- **Camera Shake** (`com.deusald.deusaldunitytools.camerashake`): a component that shakes its transform with
  `CameraShakeSettings` assets (layered Perlin noise per axis, a falloff curve, speed, strength and duration), with
  light, medium and heavy presets and optional unscaled time.

### Changed

- The **Changelog** link of every package in the Package Manager opens this changelog instead of the repository
  page.

## [4.2.0] - 2026-12-01

### Added

- **Audio** (`com.deusald.deusaldunitytools.audio`): pooled audio playback from `AudioAsset` ScriptableObjects, with
  random clips, volume and pitch ranges, looping, sound/music mixer routing and replay throttling.
- **Loading** (`com.deusald.deusaldunitytools.loading`): staged loading of game contexts defined by your own enum, with
  unload and load tasks and actions per stage, entries for every context, progress and started/completed events.
- **Sprites** (`com.deusald.deusaldunitytools.sprites`): sprite atlases loaded with Addressables and handed to
  `SpriteAtlasManager`, with early requests queued and loads in progress shared.
- **Options** (`com.deusald.deusaldunitytools.options`): game options defined as assets in panels and sections, with
  per-platform defaults, saving (PlayerPrefs by default), a localization key picker (Unity's built-in Localization
  supported out of the box) and an editor generator for a typed options manager.

### Changed

- **Pooling:** `GetFromPool`'s `parent` parameter is nullable, and the package has no nullable warnings.
- Audio, Loading, Sprites and Options require [UniTask](https://github.com/Cysharp/UniTask) 2.5.11, so the
  meta-package does too. With the OpenUPM scoped registry, add the `com.cysharp.unitask` scope; the OpenUPM CLI adds it
  for you. Sprites also requires Addressables 2.0.8 or newer.

## [4.1.0] - 2026-11-27

### Added

- **Local Packages** (`com.deusald.deusaldunitytools.localpackages`): editor tool that keeps Asset Store and OpenUPM
  packages as embedded packages in the `Packages` folder, checks them for updates and installs OpenUPM packages there.

### Fixed

- The release workflow retries installing the UPM CLI.

## [4.0.1] - 2026-11-27

### Added

- Packages are signed by Deusald and published to OpenUPM from GitHub releases, so the Package Manager shows them as
  signed (Unity 6.3+).

## [4.0.0] - 2026-11-26

### Changed

- The single `DeusaldUnityTools` package is split into one package and assembly per module, with
  `com.deusald.deusaldunitytools` as a meta-package that installs all of them. Namespaces, type names and script GUIDs
  are unchanged. If your assembly definitions referenced `DeusaldUnityTools` or `DeusaldUnityToolsEditor`, reference the
  assemblies of the modules you use instead.

[Unreleased]: https://github.com/Deusald/DeusaldUnityTools/compare/v4.4.0...HEAD
[4.4.0]: https://github.com/Deusald/DeusaldUnityTools/compare/v4.3.0...v4.4.0
[4.3.0]: https://github.com/Deusald/DeusaldUnityTools/compare/v4.2.0...v4.3.0
[4.2.0]: https://github.com/Deusald/DeusaldUnityTools/compare/v4.1.0...v4.2.0
[4.1.0]: https://github.com/Deusald/DeusaldUnityTools/compare/v4.0.1...v4.1.0
[4.0.1]: https://github.com/Deusald/DeusaldUnityTools/compare/v4.0.0...v4.0.1
[4.0.0]: https://github.com/Deusald/DeusaldUnityTools/compare/v3.2.1...v4.0.0
