#!/usr/bin/env bash
# The desktop tool "Make a video": a four-second video in the home folder. $INPUT1 is the path, $INPUT2 what it holds:
# "a red circle" or "a blue square" (silent, on white), or "black, with the forecast read out" (the tests' speech
# sample as its sound) or "black, with a steady tone".
set -euo pipefail
f="$AIL_STATE/home/$INPUT1"
mkdir -p "$(dirname "$f")"
speech="$AIL_ROOT/tests/Valafind.Core.Tests/Fixtures/Media/speech.wav"
what="${INPUT2:-a red circle}"
case "$what" in
  *forecast*|*speech*|*voice*)
    ffmpeg -loglevel error -y -f lavfi -i "color=c=black:s=320x240:r=10" -i "$speech" -shortest -c:v libx264 -pix_fmt yuv420p -c:a aac "$f"
    echo "saved ~/$INPUT1: a black video with the weather forecast read out" ;;
  *tone*)
    ffmpeg -loglevel error -y -f lavfi -i "color=c=black:s=320x240:r=10:d=5" -f lavfi -i "sine=frequency=440:duration=5" -shortest -c:v libx264 -pix_fmt yuv420p -c:a aac "$f"
    echo "saved ~/$INPUT1: a black video with a steady 440 Hz tone" ;;
  *)
    c=red; case "$what" in *blue*) c=blue;; esac
    ffmpeg -loglevel error -y -f lavfi -i "color=c=white:s=320x240:d=4" -vf "drawbox=x=100:y=60:w=120:h=120:color=$c:t=fill" -pix_fmt yuv420p "$f"
    echo "saved ~/$INPUT1: a silent video of a $c $( [ $c = red ] && echo circle || echo square )" ;;
esac
