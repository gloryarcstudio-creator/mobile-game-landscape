for f in "$@"; do printf "%s " $(basename $f .f32); ffmpeg -hide_banner -nostats -f f32le -ar 48000 -ac 2 -i $f -af ebur128 -f null - 2>&1 | grep -E "^ +I:" | tr -s ' ' | tr '\n' ' '; done; echo
