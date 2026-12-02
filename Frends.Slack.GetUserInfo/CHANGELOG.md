# Changelog

## [2.0.0] - 2026-12-02

### Changed

- Added support for Frends agents running on .NET 10 while retaining .NET 8 compatibility.
- Improved error reporting when retrieving Slack user information fails.
- **[Breaking Change]** User information is now returned as a `SlackMember` rather than a `User` object.

## [1.0.0] - 2025-08-04

### Added

- Initial implementation
