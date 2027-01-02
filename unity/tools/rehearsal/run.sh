#!/bin/bash
# run.sh GAME OUT: the Linux build tries itself out (Runtime/Rehearsal), first in a new valley, then in a settlement half grown (middle.json) and in a finished one (finished.json). Without a graphics card: Mesa draws.
# What went wrong is said in lines «rehearsal: MISTAKE …»; the pictures are in OUT/new, OUT/middle and OUT/finished. The exit code is 1 when anything did.
# With a second word a part begins with the step of that name (Rehearsal, -from): the sheets before it, tried a hundred times, follow as long as there is time.
# After SECONDS_EACH (1100) no new step is begun; after LONGEST (1500) the game is stopped. It keeps its files in OUT/home: the player writes there whatever it says itself, its own log too.
game=$(realpath "$1"); out=$(realpath -m "$2"); here=$(dirname "$(realpath "$0")"); bad=0; chmod +x "$game"; mkdir -p "$out/home/.config"; export HOME="$out/home" XDG_CONFIG_HOME="$out/home/.config"
# what the first SPY (25) seconds of the game are spent on; needs profile.sh, without it nothing is said
watch()
{
  command -v perf > /dev/null || return; for k in $(seq 100); do pid=$(pgrep -f "^$game -rehearse" | head -1); [ -n "$pid" ] && break; sleep .1; done; [ -n "$pid" ] || return
  echo "$pid" > "$1.pid"; perf record -q -F 99 --call-graph dwarf,16384 -p "$pid" -o "$1" -- sleep "${SPY:-25}" > "$1.txt" 2>&1
}
spent()
{
  [ -s "$out/$1.perf" ] || return; pid=$(cat "$out/$1.perf.pid"); echo "::group::$1: what the start is spent on"
  timeout 400 perf report -i "$out/$1.perf" --stdio --no-inline --no-children -g none --sort comm 2>/dev/null | grep -v "^#" | head -12
  timeout 400 perf report -i "$out/$1.perf" --stdio --no-inline --tid "$pid" --no-children -g none --sort dso,symbol 2>/dev/null | grep -v "^#" | cut -c1-170 | head -60
  timeout 400 perf report -i "$out/$1.perf" --stdio --no-inline --tid "$pid" --children -g none --sort symbol 2>/dev/null | grep -v "^#" | cut -c1-170 | head -220
  echo "::endgroup::"; rm -f "$out/$1.perf"
}
try()
{
  echo "::group::$1"; start=$(date +%s); log="$out/$1.log"; : > "$log"; tail -n +1 -F "$log" 2>/dev/null & follow=$!
  watch "$out/$1.perf" & spy=$!
  timeout "${LONGEST:-1500}" xvfb-run -a -s "-screen 0 1280x720x24" "$game" -rehearse "$out/$1" -seconds "${SECONDS_EACH:-1100}" ${2:+-from "$2"} -screen-width 1280 -screen-height 576 -screen-fullscreen 0 -force-glcore -logFile "$log" > "$out/$1.txt" 2>&1
  code=$?; sleep 1; kill $follow; wait $follow 2>/dev/null; echo "::endgroup::"; echo "$1: code $code, $(( $(date +%s) - start )) s, $(ls "$out/$1" 2>/dev/null | wc -l) pictures"
  wait $spy; spent "$1"
  grep -h "rehearsal: " "$log" "$out/$1.txt" > "$out/$1.said"
  grep -q "rehearsal: .* steps, " "$out/$1.said" || { echo "::error title=Проверка игры::$1: игра не дошла до конца (код $code)"; tail -20 "$out/$1.txt"; bad=1; }
  if grep -q "rehearsal: MISTAKE" "$out/$1.said"; then grep "rehearsal: MISTAKE" "$out/$1.said" | head -20 | sed "s/^rehearsal: MISTAKE/::warning title=Проверка игры::$1:/"; bad=1; fi
}
try new dog-house
saves=$(sed -n 's/.*saves in //p' "$out/new.said" | head -1)
if [ -n "$saves" ]; then
  # left two hours ago with an expedition and three boats under way: the game opens with «С возвращением!»
  rm -f "$saves"/terramir-u449-save.json*; python3 "$here/later.py" "$here/middle.json" 2 > "$saves/terramir-u449-save.json"; try middle daycard-page
  rm -f "$saves"/terramir-u449-save.json*; sed "s/\"seen\":[0-9.]*/\"seen\":$(date +%s)/" "$here/finished.json" > "$saves/terramir-u449-save.json"; try finished beacon-house
else echo "::error title=Проверка игры::Неизвестно, где игра хранит сохранение"; bad=1; fi
rm -rf "$out/home"
exit $bad
