"""sheet.py OUT COLS WIDTH picture... : a contact sheet, each picture named. With OUT ending in _ab.png and two tags first: before above after."""
import sys, os
from PIL import Image, ImageDraw
def sheet(out, files, cols, w):
    ims = [Image.open(f).convert('RGB') for f in files]; h = round(w*ims[0].height/ims[0].width)
    W = Image.new('RGB', (cols*w, -(-len(ims)//cols)*h))
    for i, (im, f) in enumerate(zip(ims, files)):
        im = im.resize((w, h), Image.LANCZOS); ImageDraw.Draw(im).text((6, 4), os.path.basename(f)[:-4], fill=(255, 255, 0)); W.paste(im, (i%cols*w, i//cols*h))
    W.save(out, quality=90)
if __name__ == '__main__': sheet(sys.argv[1], sys.argv[4:], int(sys.argv[2]), int(sys.argv[3]))
