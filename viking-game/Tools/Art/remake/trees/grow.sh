cd /a/WolfCopies/w3/ArtSource/trees
for w in ${@:-Fira Firb Firc Summer Bare}; do ("/c/Program Files/Blender Foundation/Blender 5.2/blender.exe" -b --factory-startup -P trees.py -- $w > out/$w.log 2>&1; grep -E "Error|TREE|cards|line [0-9]" out/$w.log) & done; wait
