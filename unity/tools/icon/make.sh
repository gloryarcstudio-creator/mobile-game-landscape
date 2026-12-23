#!/bin/bash
# The game's icon, the picture at its start and the sign of its messages (step U735), drawn by Icon.cs into Assets/TerraMir/Brand. About two minutes.
cd "$(dirname "$0")"; out=../../TerraMir/Assets/TerraMir/Brand; t=$(mktemp -d); mkdir -p $out
dotnet build -c Release -v q -nologo -o $t/bin icon.csproj || exit 1; draw() { dotnet $t/bin/icon.dll "$@"; }
draw $t/a w=432 h=432; cp $t/a/back.png $out/icon-back.png; cp $t/a/fore.png $out/icon-fore.png          # Android moves the two over each other and cuts them to its shape
draw $t/b zoom=1.3 mask=.2; cp $t/b/full.png $out/icon.png; draw $t/c w=192 h=192 zoom=1.2 mask=.5; cp $t/c/full.png $out/icon-round.png
draw $t/d w=2048 h=1152 spp=16 zoom=.86 down=.22 title=1; cp $t/d/full.png $out/start.png
draw $t/e sign=192; cp $t/e/sign.png $out/sign.png; rm -r $t; ls -la $out
