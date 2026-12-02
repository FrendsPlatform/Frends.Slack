# Changelog

## [2.1.0] - 2026-12-02

### Changed

- Added support for Frends 6.3+ agents while retaining support for existing .NET 8 agents.
- Errors now show the original failure by default; a custom failure message can still be provided.

## [2.0.0] - 2026-03-04

### Fixed

- Blocks JSON string is now correctly parsed to JArray before sending to Slack API.
- [Breaking change] - Input.Blocks type changed from JArray to string. Users should now provide raw JSON string instead of parsed JArray.

## [1.0.0] - 2025-06-03

### Added

- Initial implementation
