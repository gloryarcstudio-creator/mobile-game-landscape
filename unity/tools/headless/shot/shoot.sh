#!/bin/bash
# shoot.sh OUT.png "[options of run.sh] [tap=Стройка;Город;@x,y]" [options of shot.js]: plays, then draws the last frame with the game's own shaders.
# Needs glslang-tools and spirv-cross (apt), and Playwright with Chromium.
H=$(cd "$(dirname "$0")" && pwd); T=$(mktemp -d); out=$1; read -ra play <<< "$2"; shift 2
python3 "$H/shaders.py" "$T/shaders.json" > /dev/null || exit 1
UNITY_SAVE=$T/save "$H/../run.sh" "${play[@]}" clock=0 "shot=$T/frame" && node "$H/shot.js" "$T/frame" "$T/shaders.json" "$out" "$@"
rm -rf "$T"
