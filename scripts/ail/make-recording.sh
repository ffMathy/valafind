#!/usr/bin/env bash
# The desktop tool "Make a recording": a sound file in the home folder, of the kind the path's extension says
# (.wav, .mp3, .flac, .ogg). $INPUT1 is the path, $INPUT2 what it holds: "a steady tone", "the forecast" (the weather
# forecast read out, the tests' speech sample) or "N seconds of silence, then the forecast".
set -euo pipefail
f="$AIL_STATE/home/$INPUT1"
mkdir -p "$(dirname "$f")"
speech="$AIL_ROOT/tests/Valafind.Core.Tests/Fixtures/Media/speech.wav"
what="${INPUT2:-the forecast}"
case "$what" in
  *tone*) ffmpeg -loglevel error -y -f lavfi -i "sine=frequency=440:duration=5:sample_rate=16000" -ac 1 "$f"; echo "saved ~/$INPUT1: 5 seconds of a steady 440 Hz tone" ;;
  *silence*)
    s=$(grep -oE '[0-9]+' <<<"$what" | head -1); s=${s:-150}
    ffmpeg -loglevel error -y -f lavfi -t "$s" -i "anullsrc=r=16000:cl=mono" -i "$speech" \
      -filter_complex "[1:a]aresample=16000,aformat=channel_layouts=mono[b];[0:a][b]concat=n=2:v=0:a=1" "$f"
    echo "saved ~/$INPUT1: $s seconds of silence, then the forecast" ;;
  *) ffmpeg -loglevel error -y -i "$speech" "$f"; echo "saved ~/$INPUT1: the weather forecast read out" ;;
esac
