#!/bin/bash
# run.sh GAME OUT: the Linux build tries itself out (Runtime/Rehearsal), first in a new valley, then in a finished settlement (finished.json). Without a graphics card: Mesa draws.
# What went wrong is said in lines «rehearsal: MISTAKE …»; the pictures are in OUT/new and OUT/finished. The exit code is 1 when anything did.
game=$(realpath "$1"); out=$(realpath -m "$2"); here=$(dirname "$(realpath "$0")"); bad=0; chmod +x "$game"; mkdir -p "$out"
try()
{
  echo "::group::$1"; start=$(date +%s)
  timeout "${LONGEST:-1500}" xvfb-run -a -s "-screen 0 1280x720x24" "$game" -rehearse "$out/$1" -screen-width 1280 -screen-height 576 -screen-fullscreen 0 -force-glcore -logFile "$out/$1.log" 2>&1 | tee "$out/$1.txt"
  code=${PIPESTATUS[0]}; echo "::endgroup::"; echo "$1: code $code, $(( $(date +%s) - start )) s, $(ls "$out/$1" 2>/dev/null | wc -l) pictures"
  grep -q "rehearsal: .* steps, " "$out/$1.txt" || { echo "::error title=Проверка игры::$1: игра не дошла до конца (код $code)"; tail -40 "$out/$1.log"; bad=1; }
  if grep -q "rehearsal: MISTAKE" "$out/$1.txt"; then grep "rehearsal: MISTAKE" "$out/$1.txt" | head -20 | sed "s/^rehearsal: MISTAKE/::warning title=Проверка игры::$1:/"; bad=1; fi
}
try new
saves=$(sed -n 's/.*saves in //p' "$out/new.txt" | head -1)
if [ -n "$saves" ]; then rm -f "$saves"/terramir-u449-save.json*; sed "s/\"seen\":[0-9.]*/\"seen\":$(date +%s)/" "$here/finished.json" > "$saves/terramir-u449-save.json"; try finished; fi
exit $bad
