import numpy as np,sys
from PIL import Image
for w in sys.argv[1:]:
    d=np.load(f'out/{w}.npz'); a=np.clip(d['alpha'].astype('f'),0,1)[...,None]; t=np.clip(d['tint'].astype('f'),0,1)**(1/2.2)*(.35+.65*d['shade'].astype('f')[...,None]); n=d['normal'].astype('f')*.5+.5
    A=t*a+(1-a)*.75; N=n*a+(1-a)*.5; Image.fromarray((np.clip(np.concatenate([A,N],1),0,1)[::-1]*255).astype('u1')).resize((2000,1000),3).save(f'out/{w}_view.png')
