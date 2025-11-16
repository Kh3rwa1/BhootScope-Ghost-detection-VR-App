#!/bin/bash

# BhootScope Test Runner Script
# Runs Unity tests and generates coverage reports

set -e

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m'

# Configuration
UNITY_PATH="/Applications/Unity/Hub/Editor/2022.3.15f1/Unity.app/Contents/MacOS/Unity"
PROJECT_PATH="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
TEST_RESULTS_PATH="$PROJECT_PATH/TestResults"
COVERAGE_PATH="$PROJECT_PATH/CodeCoverage"

# Default values
TEST_MODE="All"
GENERATE_COVERAGE=false
OPEN_RESULTS=false

print_info() {
    echo -e "${GREEN}[INFO]${NC} $1"
}

print_warning() {
    echo -e "${YELLOW}[WARN]${NC} $1"
}

print_error() {
    echo -e "${RED}[ERROR]${NC} $1"
}

usage() {
    cat << EOF
Usage: $0 [OPTIONS]

Run Unity tests for BhootScope.

OPTIONS:
    -m, --mode <mode>           Test mode (EditMode, PlayMode, All)
                                Default: All
    -c, --coverage              Generate code coverage report
    -o, --open                  Open test results after completion
    -h, --help                  Show this help message

EXAMPLES:
    $0 --mode EditMode
    $0 -m PlayMode --coverage
    $0 --mode All --coverage --open

EOF
    exit 0
}

# Parse arguments
while [[ $# -gt 0 ]]; do
    case $1 in
        -m|--mode)
            TEST_MODE="$2"
            shift 2
            ;;
        -c|--coverage)
            GENERATE_COVERAGE=true
            shift
            ;;
        -o|--open)
            OPEN_RESULTS=true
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

# Validate test mode
if [[ ! "$TEST_MODE" =~ ^(EditMode|PlayMode|All)$ ]]; then
    print_error "Invalid test mode: $TEST_MODE"
    exit 1
fi

# Check Unity installation
if [ ! -f "$UNITY_PATH" ]; then
    print_error "Unity not found at: $UNITY_PATH"
    exit 1
fi

# Create results directory
mkdir -p "$TEST_RESULTS_PATH"
if [ "$GENERATE_COVERAGE" = true ]; then
    mkdir -p "$COVERAGE_PATH"
fi

# Function to run tests
run_tests() {
    local mode=$1
    local log_file="$TEST_RESULTS_PATH/${mode}_test.log"

    print_info "Running $mode tests..."

    local coverage_options=""
    if [ "$GENERATE_COVERAGE" = true ]; then
        coverage_options="-enableCodeCoverage -coverageResultsPath $COVERAGE_PATH -coverageOptions generateAdditionalMetrics;generateHtmlReport;generateBadgeReport"
    fi

    "$UNITY_PATH" \
        -runTests \
        -batchmode \
        -nographics \
        -projectPath "$PROJECT_PATH" \
        -testPlatform "$mode" \
        -testResults "$TEST_RESULTS_PATH/${mode}_results.xml" \
        $coverage_options \
        -logFile "$log_file" || {
            print_error "$mode tests failed! Check log: $log_file"
            return 1
        }

    print_info "$mode tests completed successfully"
    return 0
}

# Function to parse test results
parse_results() {
    local results_file=$1

    if [ ! -f "$results_file" ]; then
        print_warning "Results file not found: $results_file"
        return
    fi

    print_info "Test Results:"

    # Simple XML parsing (requires xmllint or similar)
    if command -v xmllint &> /dev/null; then
        local total=$(xmllint --xpath "count(//test-case)" "$results_file")
        local passed=$(xmllint --xpath "count(//test-case[@result='Passed'])" "$results_file")
        local failed=$(xmllint --xpath "count(//test-case[@result='Failed'])" "$results_file")

        echo "  Total: $total"
        echo "  Passed: $passed"
        echo "  Failed: $failed"

        if [ "$failed" -gt 0 ]; then
            print_error "Some tests failed!"
            return 1
        else
            print_info "All tests passed!"
        fi
    else
        print_warning "xmllint not available, cannot parse detailed results"
    fi
}

# Function to generate coverage summary
coverage_summary() {
    if [ "$GENERATE_COVERAGE" = false ]; then
        return
    fi

    print_info "Code Coverage Summary:"

    local summary_file="$COVERAGE_PATH/Summary.xml"
    if [ -f "$summary_file" ]; then
        if command -v xmllint &> /dev/null; then
            local line_coverage=$(xmllint --xpath "string(//Summary/@lineCoverage)" "$summary_file")
            local branch_coverage=$(xmllint --xpath "string(//Summary/@branchCoverage)" "$summary_file")

            echo "  Line Coverage: ${line_coverage}%"
            echo "  Branch Coverage: ${branch_coverage}%"

            # Check if coverage meets minimum threshold
            local min_coverage=90
            if (( $(echo "$line_coverage < $min_coverage" | bc -l) )); then
                print_warning "Line coverage below ${min_coverage}% threshold!"
            else
                print_info "Coverage meets ${min_coverage}% threshold"
            fi
        fi
    else
        print_warning "Coverage summary not found"
    fi

    local html_report="$COVERAGE_PATH/index.html"
    if [ -f "$html_report" ]; then
        print_info "HTML coverage report: $html_report"
    fi
}

# Function to open results
open_results() {
    if [ "$OPEN_RESULTS" = false ]; then
        return
    fi

    local html_report="$COVERAGE_PATH/index.html"
    if [ -f "$html_report" ]; then
        print_info "Opening coverage report..."
        if [[ "$OSTYPE" == "darwin"* ]]; then
            open "$html_report"
        elif [[ "$OSTYPE" == "linux-gnu"* ]]; then
            xdg-open "$html_report"
        fi
    fi
}

# Main execution
main() {
    print_info "=== BhootScope Test Runner ==="
    print_info "Project: $PROJECT_PATH"
    print_info "Test Mode: $TEST_MODE"

    local test_failed=false

    case $TEST_MODE in
        EditMode)
            run_tests "EditMode" || test_failed=true
            parse_results "$TEST_RESULTS_PATH/EditMode_results.xml"
            ;;
        PlayMode)
            run_tests "PlayMode" || test_failed=true
            parse_results "$TEST_RESULTS_PATH/PlayMode_results.xml"
            ;;
        All)
            run_tests "EditMode" || test_failed=true
            parse_results "$TEST_RESULTS_PATH/EditMode_results.xml"

            run_tests "PlayMode" || test_failed=true
            parse_results "$TEST_RESULTS_PATH/PlayMode_results.xml"
            ;;
    esac

    coverage_summary
    open_results

    if [ "$test_failed" = true ]; then
        print_error "=== Tests Failed ==="
        exit 1
    else
        print_info "=== All Tests Passed ==="
        exit 0
    fi
}

main
