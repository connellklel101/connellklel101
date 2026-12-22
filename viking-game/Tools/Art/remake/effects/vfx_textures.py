# Makes the effect maps: FlameNoise (tileable), Vapour, Splat and Chips (2x2 sheets: RG normal, B depth, A cover).
import numpy as np, sys
from PIL import Image
out=sys.argv[1]
def tile(n,cells,rng):
    g=rng.random((cells,cells)); x=np.arange(n)*cells/n; i=x.astype(int); f=x-i; j=(i+1)%cells
    a=g[i][:,i]*(1-f)+g[i][:,j]*f; b=g[j][:,i]*(1-f)+g[j][:,j]*f
    return a*(1-f[:,None])+b*f[:,None]
def fbm(n,low,slope,seed,ridge=False):   # filtered white noise: tiles, and has no grid in it
    w=np.fft.rfft2(np.random.default_rng(seed).standard_normal((n,n)))
    f=np.sqrt((np.fft.fftfreq(n)[:,None]*n)**2+(np.fft.rfftfreq(n)[None]*n)**2)
    s=np.fft.irfft2(w*np.where(f<low*.5,0,1/np.maximum(f,low)**slope),(n,n)); s/=s.std()
    if ridge: s=-np.abs(s)
    lo,hi=np.percentile(s,[.5,99.5]); return np.clip((s-lo)/(hi-lo),0,1)
def blur(a,s):
    f=np.fft.fftfreq(a.shape[0])[:,None]**2+np.fft.rfftfreq(a.shape[1])[None]**2
    return np.fft.irfft2(np.fft.rfft2(a)*np.exp(-2*(np.pi*s)**2*f),a.shape)
save=lambda n,*c:Image.fromarray((np.clip(np.dstack(c),0,1)*255+.5).astype('u1')).save(out+'/'+n+'.png')
N=256
save('FlameNoise',fbm(N,4,1.9,1),fbm(N,5,2.4,2,True),fbm(N,2,2.2,3))
S=256
yy,xx=np.mgrid[0:S,0:S]/(S-1)*2-1
def normal(h,k):
    gy,gx=np.gradient(h*S/2); nx,ny=-gx*k,gy*k
    l=np.sqrt(nx*nx+ny*ny+1); return nx/l*.5+.5,ny/l*.5+.5
def puff(seed):
    rng=np.random.default_rng(seed); wx=fbm(S,3,2.2,seed+50)-.5; wy=fbm(S,3,2.2,seed+90)-.5
    X=xx+wx*.34; Y=yy+wy*.34; h=np.zeros((S,S))
    for _ in range(60):
        r=rng.uniform(.14,.40); a=rng.uniform(0,2*np.pi); d=np.sqrt(rng.random())*(.80-r)
        q=1-((X-d*np.cos(a))**2+(Y-d*np.sin(a))**2)/r**2
        h=np.log(np.exp(8*h)+np.exp(8*np.sqrt(np.clip(q,0,1))*r*1.5))/8
    h-=h.min(); h/=h.max(); curl=fbm(S,5,1.75,seed+7); rad=np.sqrt(X*X+Y*Y)
    a=np.clip(1-(rad/1.0)**2,0,1)**1.35*(.42+.58*h)-(1-curl)*(.16+.42*rad)
    a=np.clip(a*1.45,0,1)*np.clip((1-np.sqrt(xx*xx+yy*yy))/.18,0,1); a=blur(a,1.5)
    nx,ny=normal(blur(h*.8+curl*.25,3),.75); return nx,ny,np.clip(.5*h+.5*curl,0,1),np.clip(a,0,1)
def splat(seed):
    rng=np.random.default_rng(seed); f=np.full((S,S),0.)
    def blob(cx,cy,rx,ry,t):
        c,s=np.cos(t),np.sin(t); u=((xx-cx)*c+(yy-cy)*s)/rx; v=(-(xx-cx)*s+(yy-cy)*c)/ry
        return np.exp(-(u*u+v*v)*1.6)
    f+=1.6*blob(0,0,.30,.25,rng.uniform(0,3))
    for _ in range(9):
        t=rng.uniform(0,2*np.pi); d=rng.uniform(.18,.34); f+=.8*blob(d*np.cos(t),d*np.sin(t),.13,.09,t)
    for _ in range(26):
        t=rng.uniform(0,2*np.pi); d=rng.uniform(.42,.86); r=rng.uniform(.018,.055)*(1.3-d*.6); f+=1.3*blob(d*np.cos(t),d*np.sin(t),r*rng.uniform(1,2.4),r,t)
    f+=(fbm(S,9,2,seed+11)-.5)*.35*(f>.05)
    a=np.clip((f-.42)/.10,0,1); h=blur(np.clip(f-.38,0,.9)**.5*a,1.6); nx,ny=normal(h,.10)
    return nx,ny,np.clip(h,0,1),blur(a,.8)
def chip(seed):
    rng=np.random.default_rng(seed); w=rng.uniform(.10,.17); bend=rng.uniform(-.12,.12)
    jag=(fbm(S,14,1.6,seed+5)-.5); grain=tile(S,32,rng)[S//2][:,None]*np.ones(S)
    v=yy-bend*xx*xx; end=.80+.5*jag
    a=np.clip((w*(1-.55*np.abs(xx)**2)+jag*.05-abs(v))*60,0,1)*np.clip((end-abs(xx))*25,0,1)
    h=np.sqrt(np.clip(1-(v/w)**2,0,1)); nx,ny=normal(h*.12,.8)
    return nx,ny,.55+.45*grain*np.clip(h,.3,1),a
def sheet(name,make,seeds):
    c=[make(s) for s in seeds]
    save(name,*[np.vstack([np.hstack([c[0][k],c[1][k]]),np.hstack([c[2][k],c[3][k]])]) for k in range(4)])
sheet('Vapour',puff,[21,22,23,24]); sheet('Splat',splat,[31,32,33,34]); sheet('Chips',chip,[41,42,43,44])
def ring(seed):
    X=xx+(fbm(S,3,2,seed)-.5)*.10; Y=yy+(fbm(S,3,2,seed+1)-.5)*.10; r=np.sqrt(X*X+Y*Y)
    w=np.exp(-((r-.78)/.085)**2)+.55*np.exp(-((r-.52)/.07)**2)
    nx,ny=normal(w*.09,.9); return nx,ny,np.clip(w,0,1),np.clip(w,0,1)*np.clip((1-np.sqrt(xx*xx+yy*yy))/.1,0,1)*(.45+.55*fbm(S,4,2,seed+2))
sheet('Rings',ring,[61,62,63,64])
