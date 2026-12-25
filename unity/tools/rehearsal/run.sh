#!/bin/bash
# run.sh GAME OUT: the Linux build tries itself out (Runtime/Rehearsal), first in a new valley, then in a finished settlement (finished.json). Without a graphics card: Mesa draws.
# What went wrong is said in lines «rehearsal: MISTAKE …»; the pictures are in OUT/new and OUT/finished. The exit code is 1 when anything did.
# After SECONDS_EACH (1100) no new step is begun; after LONGEST (1500) the game is stopped. It keeps its files in OUT/home: the player writes there whatever it says itself, its own log too.
game=$(realpath "$1"); out=$(realpath -m "$2"); here=$(dirname "$(realpath "$0")"); bad=0; chmod +x "$game"; mkdir -p "$out/home/.config"; export HOME="$out/home" XDG_CONFIG_HOME="$out/home/.config"
try()
{
  echo "::group::$1"; start=$(date +%s); log="$out/$1.log"; : > "$log"; tail -n +1 -F "$log" 2>/dev/null & follow=$!
  timeout "${LONGEST:-1500}" xvfb-run -a -s "-screen 0 1280x720x24" "$game" -rehearse "$out/$1" -seconds "${SECONDS_EACH:-1100}" -screen-width 1280 -screen-height 576 -screen-fullscreen 0 -force-glcore -logFile "$log" > "$out/$1.txt" 2>&1
  code=$?; sleep 1; kill $follow; wait $follow 2>/dev/null; echo "::endgroup::"; echo "$1: code $code, $(( $(date +%s) - start )) s, $(ls "$out/$1" 2>/dev/null | wc -l) pictures"
  grep -h "rehearsal: " "$log" "$out/$1.txt" > "$out/$1.said"
  grep -q "rehearsal: .* steps, " "$out/$1.said" || { echo "::error title=Проверка игры::$1: игра не дошла до конца (код $code)"; tail -20 "$out/$1.txt"; bad=1; }
  if grep -q "rehearsal: MISTAKE" "$out/$1.said"; then grep "rehearsal: MISTAKE" "$out/$1.said" | head -20 | sed "s/^rehearsal: MISTAKE/::warning title=Проверка игры::$1:/"; bad=1; fi
}
try new
saves=$(sed -n 's/.*saves in //p' "$out/new.said" | head -1)
if [ -n "$saves" ]; then rm -f "$saves"/terramir-u449-save.json*; sed "s/\"seen\":[0-9.]*/\"seen\":$(date +%s)/" "$here/finished.json" > "$saves/terramir-u449-save.json"; try finished; else echo "::error title=Проверка игры::Неизвестно, где игра хранит сохранение"; bad=1; fi
rm -rf "$out/home"
exit $bad
