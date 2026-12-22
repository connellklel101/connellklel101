#!/bin/bash
# Builds the named pieces side by side: kit.sh [--look] BurhHall Chapel ...
cd "$(dirname "$0")"; L=""; [ "$1" = "--look" ] && { L="--look"; shift; }; T=$(mktemp -d)
for h in "$@"; do "/c/Program Files/Blender Foundation/Blender 5.2/blender.exe" -b --factory-startup --python-exit-code 1 --python build.py -- $h $L > $T/$h.log 2>&1 & done; wait
grep -h "^\[\|Error\|line [0-9]" $T/*.log
