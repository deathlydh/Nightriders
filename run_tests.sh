#!/bin/bash
# Unity test runner on Linux, if it exists
/opt/unity/Editor/Unity -runTests -batchmode -projectPath $(pwd) -testResults $(pwd)/test_results.xml -testPlatform EditMode
