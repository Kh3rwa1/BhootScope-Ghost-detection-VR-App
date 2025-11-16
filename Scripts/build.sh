#!/bin/bash

# BhootScope Build Script
# Automates building for multiple VR platforms

set -e  # Exit on error

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

# Configuration
UNITY_PATH="/Applications/Unity/Hub/Editor/2022.3.15f1/Unity.app/Contents/MacOS/Unity"
PROJECT_PATH="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
BUILD_PATH="$PROJECT_PATH/builds"
LOG_FILE="$PROJECT_PATH/build.log"

# Default values
BUILD_TARGET="Quest"
BUILD_TYPE="Development"
CLEAN_BUILD=false

# Function to print colored output
print_info() {
    echo -e "${GREEN}[INFO]${NC} $1"
}

print_warning() {
    echo -e "${YELLOW}[WARN]${NC} $1"
}

print_error() {
    echo -e "${RED}[ERROR]${NC} $1"
}

# Function to show usage
usage() {
    cat << EOF
Usage: $0 [OPTIONS]

Build BhootScope VR App for multiple platforms.

OPTIONS:
    -p, --platform <platform>    Target platform (Quest, SteamVR, PCVR, All)
                                 Default: Quest
    -t, --type <type>           Build type (Development, Release)
                                Default: Development
    -c, --clean                 Clean build (delete previous builds)
    -h, --help                  Show this help message

EXAMPLES:
    $0 --platform Quest --type Development
    $0 -p All -t Release --clean
    $0 --help

PLATFORMS:
    Quest      - Meta Quest (Android)
    SteamVR    - SteamVR (Windows)
    PCVR       - PC VR (Windows)
    All        - Build for all platforms

EOF
    exit 0
}

# Parse command line arguments
while [[ $# -gt 0 ]]; do
    case $1 in
        -p|--platform)
            BUILD_TARGET="$2"
            shift 2
            ;;
        -t|--type)
            BUILD_TYPE="$2"
            shift 2
            ;;
        -c|--clean)
            CLEAN_BUILD=true
            shift
            ;;
        -h|--help)
            usage
            ;;
        *)
            print_error "Unknown option: $1"
            usage
            ;;
    esac
done

# Validate build type
if [[ ! "$BUILD_TYPE" =~ ^(Development|Release)$ ]]; then
    print_error "Invalid build type: $BUILD_TYPE"
    print_info "Valid types: Development, Release"
    exit 1
fi

# Function to check Unity installation
check_unity() {
    if [ ! -f "$UNITY_PATH" ]; then
        print_error "Unity not found at: $UNITY_PATH"
        print_info "Please update UNITY_PATH in this script"
        exit 1
    fi
    print_info "Unity found: $UNITY_PATH"
}

# Function to clean previous builds
clean_builds() {
    if [ "$CLEAN_BUILD" = true ]; then
        print_warning "Cleaning previous builds..."
        rm -rf "$BUILD_PATH"
        print_info "Previous builds cleaned"
    fi
}

# Function to create build directory
create_build_dir() {
    local platform=$1
    local build_dir="$BUILD_PATH/$platform"

    if [ ! -d "$build_dir" ]; then
        mkdir -p "$build_dir"
        print_info "Created build directory: $build_dir"
    fi
}

# Function to build for a specific platform
build_platform() {
    local platform=$1
    local unity_platform=$2
    local build_name=$3

    print_info "Building for $platform..."
    print_info "Build type: $BUILD_TYPE"

    create_build_dir "$platform"

    local build_path="$BUILD_PATH/$platform/$build_name"
    local build_options=""

    if [ "$BUILD_TYPE" = "Development" ]; then
        build_options="-buildTarget $unity_platform -Development -AllowDebugging"
    else
        build_options="-buildTarget $unity_platform"
    fi

    # Execute Unity build
    "$UNITY_PATH" \
        -quit \
        -batchmode \
        -nographics \
        -projectPath "$PROJECT_PATH" \
        -executeMethod BuildScript.Build$platform \
        -buildPath "$build_path" \
        $build_options \
        -logFile "$LOG_FILE" || {
            print_error "Build failed for $platform. Check log: $LOG_FILE"
            return 1
        }

    print_info "Build completed: $build_path"
    return 0
}

# Function to build for Quest (Android)
build_quest() {
    print_info "=== Building for Meta Quest ==="
    build_platform "Quest" "Android" "BhootScope.apk"
}

# Function to build for SteamVR (Windows)
build_steamvr() {
    print_info "=== Building for SteamVR (Windows) ==="
    build_platform "SteamVR" "StandaloneWindows64" "BhootScope.exe"
}

# Function to build for PC VR
build_pcvr() {
    print_info "=== Building for PC VR ==="
    build_platform "PCVR" "StandaloneWindows64" "BhootScope-PCVR.exe"
}

# Function to create version file
create_version_file() {
    local version_file="$BUILD_PATH/version.txt"
    local git_commit=$(git rev-parse --short HEAD 2>/dev/null || echo "unknown")
    local build_date=$(date +"%Y-%m-%d %H:%M:%S")

    cat > "$version_file" << EOF
BhootScope VR Ghost Detection App
Build Date: $build_date
Git Commit: $git_commit
Build Type: $BUILD_TYPE
Platform: $BUILD_TARGET
EOF

    print_info "Version file created: $version_file"
}

# Main build process
main() {
    print_info "=== BhootScope Build Script ==="
    print_info "Project: $PROJECT_PATH"
    print_info "Target: $BUILD_TARGET"
    print_info "Type: $BUILD_TYPE"

    check_unity
    clean_builds

    # Build based on target
    case $BUILD_TARGET in
        Quest)
            build_quest
            ;;
        SteamVR)
            build_steamvr
            ;;
        PCVR)
            build_pcvr
            ;;
        All)
            build_quest
            build_steamvr
            build_pcvr
            ;;
        *)
            print_error "Unknown platform: $BUILD_TARGET"
            usage
            ;;
    esac

    create_version_file

    print_info "=== Build Process Complete ==="
    print_info "Builds location: $BUILD_PATH"
}

# Run main function
main
