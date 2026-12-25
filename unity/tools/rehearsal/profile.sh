#!/bin/bash
# profile.sh GAME: gives the Linux build the names of its functions back, so that perf can say what the start is spent on (run.sh). Everything here may fail: the rehearsal goes on without it.
game=$(realpath "$1"); dir=$(dirname "$game"); so="$dir/GameAssembly.so"; names=$(find "$dir" -name GameAssembly.debug | head -1)
sudo apt-get install -yq elfutils "linux-tools-$(uname -r)" > /dev/null 2>&1 || sudo apt-get install -yq elfutils linux-tools-azure linux-tools-common > /dev/null 2>&1
sudo sysctl -q kernel.perf_event_paranoid=-1 kernel.kptr_restrict=0
[ -n "$names" ] && eu-unstrip -f -o "$so.full" "$so" "$names" && mv "$so.full" "$so" && chmod +x "$so" && ls -la "$so"
perf --version
