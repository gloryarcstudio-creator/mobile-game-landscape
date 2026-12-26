#!/bin/bash
# monkey.sh SEED [TIMES] [options…]: the player who presses everything (Monkey.cs), TIMES (3) times over one save, the game closed and opened again between them. FROM=folder: a save to begin with.
cd "$(dirname "$0")"; seed=$1; times=${2:-3}; shift; shift
export UNITY_RES=$PWD/../../TerraMir/Assets/TerraMir/Resources/ UNITY_SAVE=$(mktemp -d); [ -n "$FROM" ] && cp -r "$FROM/." "$UNITY_SAVE"
for ((n = 0; n < times; n++)); do dotnet "${GAME:-/tmp/shotbin}/Game.dll" monkey=$((seed * 100 + n)) $([ -n "$FROM$(ls "$UNITY_SAVE")" ] && echo save=1) dt=.1 "$@" | grep -v "^boot"; done; [ -n "$KEEP" ] && cp -r "$UNITY_SAVE/." "$KEEP"; rm -r "$UNITY_SAVE"
