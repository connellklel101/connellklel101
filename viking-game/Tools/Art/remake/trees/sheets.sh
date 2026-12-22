cd /a/WolfCopies/w3/ArtSource/trees; P=/c/Users/conne/AppData/Local/Programs/Python/Python312/python.exe
for w in fir leaf bare; do ("/c/Program Files/Blender Foundation/Blender 5.2/blender.exe" -b --factory-startup -P twigs.py -- $w > out/$w.log 2>&1; grep -E "Error|shot|fit|line [0-9]" out/$w.log | tr '\n' ' ') & done; wait
$P sheet.py fir leaf bare; $P pack.py
