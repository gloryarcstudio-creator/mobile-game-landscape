#!/bin/bash
# robot.sh DAYS[,MINUTES,TIMES] [skip=1] [ads=1] ...: the robot player (Robot.cs), the game closed and opened again from its save between the times.
# Game.dll is looked for in $GAME (the folder it was built to), the save goes to a folder of its own.
cd "$(dirname "$0")"; how=$1; shift; days=${how%%,*}; times=$(echo "$how,," | cut -d, -f3); times=${times:-4}
export UNITY_RES=$PWD/../../TerraMir/Assets/TerraMir/Resources/ UNITY_SAVE=$(mktemp -d)
[ -n "$FROM" ] && cp -r "$KEEP/$FROM/." "$UNITY_SAVE"      # KEEP=folder: a copy of the save after each time; FROM=n: go on after the n-th (from 0) of that folder
for ((n = ${FROM:--1} + 1; n < days * times; n++)); do
  out=$(dotnet "${GAME:-/tmp/shotbin}/Game.dll" robot=$how session=$n $([ $n -gt 0 ] && echo save=1) dt=.1 "$@"); echo "$out" | grep -v "^boot"; [ -n "$KEEP" ] && mkdir -p "$KEEP/$n" && cp -r "$UNITY_SAVE/." "$KEEP/$n"; echo "$out" | grep -q "^the end" && break
done; rm -r "$UNITY_SAVE"
