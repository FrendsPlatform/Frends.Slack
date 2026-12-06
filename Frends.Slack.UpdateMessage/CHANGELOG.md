# Changelog

## [3.0.0] - 2026-12-02

### Changed

- Added .NET 10 (`net10.0`) as a target framework alongside `net8.0`.
- **[Breaking Change]** Errors now retain their original exception details; by default, the original error message is shown unless a custom error message is set.

## [2.0.0] - 2026-03-04

### Fixed

- Blocks JSON string is now correctly parsed to JArray before sending to Slack API.
- [Breaking change] - Input.Blocks type changed from JArray to string. Users should now provide raw JSON string instead of parsed JArray.

## [1.0.0] - 2025-06-09

### Added

- Initial implementation
