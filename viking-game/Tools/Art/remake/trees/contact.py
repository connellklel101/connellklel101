import sys,glob,os
from PIL import Image
out,cols,*fs=sys.argv[1:]; cols=int(cols); w,h=(1920//cols),(1920//cols*9//16)
S=Image.new('RGB',(w*cols,h*((len(fs)+cols-1)//cols)))
for i,f in enumerate(fs): S.paste(Image.open(f).convert('RGB').resize((w,h),3),(i%cols*w,i//cols*h))
S.save(out)
