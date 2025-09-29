#!/bin/bash

# DirCodec CLI Helper Script
# This script provides easier access to DirCodec functionality

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_PATH="$SCRIPT_DIR/DirCodec.CLI"

# Function to display usage
usage() {
    echo "DirCodec - Directory Information Encoder/Decoder"
    echo ""
    echo "Usage:"
    echo "  $0 encode <directory_path>    - Encode directory structure"
    echo "  $0 decode '<encoded_string>'  - Decode encoded string"
    echo "  $0 help                       - Show this help message"
    echo ""
    echo "Examples:"
    echo "  $0 encode /home/user/Documents"
    echo "  $0 decode '\$3;Text;0;Doc;0;readme.txt;1#'"
    echo ""
    echo "Note: Make sure .NET 8.0 SDK is installed and project is built"
}

# Check if .NET is available
if ! command -v dotnet &> /dev/null; then
    echo "Error: .NET SDK not found. Please install .NET 8.0 SDK or later."
    echo "Download from: https://dotnet.microsoft.com/download"
    exit 1
fi

# Check if project exists
if [ ! -f "$PROJECT_PATH/DirCodec.CLI.csproj" ]; then
    echo "Error: DirCodec.CLI project not found at $PROJECT_PATH"
    exit 1
fi

# Handle commands
case "${1:-}" in
    "encode")
        if [ -z "${2:-}" ]; then
            echo "Error: Directory path required for encode command"
            usage
            exit 1
        fi
        dotnet run --project "$PROJECT_PATH" -- encode "$2"
        ;;
    "decode")
        if [ -z "${2:-}" ]; then
            echo "Error: Encoded string required for decode command"
            usage
            exit 1
        fi
        dotnet run --project "$PROJECT_PATH" -- decode "$2"
        ;;
    "help"|"-h"|"--help"|"")
        usage
        ;;
    *)
        echo "Error: Unknown command '$1'"
        echo ""
        usage
        exit 1
        ;;
esac
