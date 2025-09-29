# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added
- Initial release of DirCodec CLI tool
- Directory encoding/decoding functionality
- Support for .NET 8.0

## [1.0.0] - 2025-09-29

### Added
- **Core Library (EnDeCodeDirInfo)**:
  - `encode(string path)` method - Converts directory structure to encoded string
  - `decode(string S)` method - Decodes encoded string back to directory listing
  - Smart sorting: folders first, then files, alphabetically within each group
  - Validation for special characters (`;`, `$`, `#`) in file/folder names
  - Non-recursive directory reading (level 1 only)

- **CLI Application (DirCodec.CLI)**:
  - Command-line interface for encoding/decoding operations
  - Usage help and examples
  - Error handling with meaningful error messages
  - Cross-platform support (Windows, Linux, macOS)

- **Documentation**:
  - Comprehensive README.md with usage examples
  - MIT License
  - .gitignore file for .NET projects
  - This CHANGELOG file

### Technical Details
- Target Framework: .NET 8.0
- Language: C# 11.0
- Nullable reference types enabled
- Implicit usings enabled

### Encoding Format
The encoding format follows this structure:
```
$<count>;<name1>;<flag1>;<name2>;<flag2>;...#
```
- `$`: Start delimiter
- `count`: Total number of items
- `name`: Item name
- `flag`: `0` for folder, `1` for file
- `#`: End delimiter

### Examples
```bash
# Encode directory
dotnet run --project DirCodec.CLI -- encode /path/to/directory
# Output: $3;Documents;0;Images;0;config.txt;1#

# Decode string
dotnet run --project DirCodec.CLI -- decode '$3;Documents;0;Images;0;config.txt;1#'
# Output:
# Tổng mục: 3
# Folder : Documents
# Folder : Images
# File   : config.txt
```

### Known Limitations
- File/folder names cannot contain special characters: `;`, `$`, `#`
- Only reads first level of directory (non-recursive)
- Case-insensitive sorting

[Unreleased]: https://github.com/yourusername/dircodec/compare/v1.0.0...HEAD
[1.0.0]: https://github.com/yourusername/dircodec/releases/tag/v1.0.0
