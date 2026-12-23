#!/bin/bash
# run.sh [seconds=N] [mid|late] [tour|round=N] … (Play.cs lists them): builds the game against the stand-in for Unity and plays it. Needs the .NET 8 SDK and Python.
D=$(cd "$(dirname "$0")" && pwd); export UNITY_RES=$D/../../TerraMir/Assets/TerraMir/Resources/
python3 "$D/prof.py" > /dev/null && dotnet build -c Release -v q -nologo "$D/game.csproj" 2>&1 | grep -E " error " | sort -u | sed 's/ \[.*//' | head -20
exec dotnet "$D/bin/Release/net8.0/Game.dll" "$@"
