"""The title's sea, made from shaped noise: four hull crashes, a looping sea bed and a looping hull creak.
Run: python sea_sounds.py <out folder>. Every loop is built in the frequency domain, so it has no seam."""
import sys, wave
import numpy as np

R = 44100
rng = np.random.default_rng(867)


def noise(n, low, high, tilt=0.0):
    """Periodic noise between two frequencies, rolling off by `tilt` powers of f."""
    f = np.fft.rfftfreq(n, 1 / R)
    band = 1 / (1 + (low / np.maximum(f, 1)) ** 4) / (1 + (f / high) ** 4) * np.maximum(f, 20) ** -tilt
    x = np.fft.irfft(band * np.exp(2j * np.pi * rng.random(f.size)), n)
    return x / x.std()


def swell(n, bumps, sharp):
    """A slow periodic rise and fall between 0 and 1, never quite the same twice within the loop."""
    t = np.arange(n) / n
    s = sum(np.sin(2 * np.pi * (k * t + rng.random())) / (1 + abs(k - bumps)) for k in range(max(1, bumps - 2), bumps + 3))
    s = (s - s.min()) / (s.max() - s.min())
    return s ** sharp


def save(name, x, peak):
    x = x / np.abs(x).max() * peak
    d = (x.T.reshape(-1) if x.ndim == 2 else x)
    with wave.open(f"{sys.argv[1]}/{name}.wav", "wb") as w:
        w.setnchannels(2 if x.ndim == 2 else 1); w.setsampwidth(2); w.setframerate(R)
        w.writeframes((d * 32767).astype("<i2").tobytes())
    print(name, f"{x.shape[-1] / R:.1f} s, rms {20 * np.log10(np.sqrt((x ** 2).mean())):.1f} dB")


def env(t, at, rise, fall):
    u = t - at
    return np.where(u < 0, 0, (1 - np.exp(-np.maximum(u, 0) / rise)) * np.exp(-np.maximum(u, 0) / fall))


def crash(i):
    n = int(R * 3.6); t = np.arange(n) / R
    f0 = 62 + 9 * i
    sweep = np.cumsum(f0 * (1 + .55 * np.exp(-t / .05))) / R
    thud = np.sin(2 * np.pi * sweep) * env(t, .02, .004, .17) * 1.1
    planks = sum(np.sin(2 * np.pi * f * t + rng.random() * 6) * env(t, .02, .002, d) * a
                 for f, d, a in ((143 + 11 * i, .09, .5), (231 + 7 * i, .06, .32), (388 - 13 * i, .035, .2)))
    body = noise(n, 90, 900, .8) * env(t, .015, .03, .42 + .05 * i) * .62
    burst = noise(n, 700, 7500, .35) * env(t, .05, .07, .5 + .06 * i) * .42
    # Spray coming back down: many small separate drops, thinning out.
    rain = np.zeros(n)
    for _ in range(900):
        at = int(R * (.35 + rng.gamma(2.2, .34)))
        m = int(R * rng.uniform(.004, .014))
        if at + m >= n: continue
        k = np.arange(m) / R
        rain[at:at + m] += np.sin(2 * np.pi * rng.uniform(1100, 5200) * k * (1 + 9 * k)) * np.exp(-k * 520) * rng.uniform(.05, .3)
    hiss = noise(n, 2500, 11000, .2) * env(t, .3, .25, .75) * .12
    x = thud + planks * .55 + body + burst + rain * .5 + hiss
    fade = np.clip((n - np.arange(n)) / (R * .5), 0, 1)
    return np.tanh(x * .75) * fade


def bed():
    n = R * 24; out = []
    shared = swell(n, 5, 1.3)
    deep = noise(n, 35, 210, .9)
    for _ in range(2):
        wash = noise(n, 220, 1900, .7) * (.35 + .65 * swell(n, 6, 1.6))
        rush = noise(n, 900, 6500, .45) * (.12 + .5 * shared * swell(n, 9, 1.4))
        wind = noise(n, 260, 620, .3) * (.1 + .3 * swell(n, 3, 2.0))
        out.append(deep * (.4 + .5 * shared) * .7 + wash * .55 + rush * .42 + wind * .3)
    return np.array(out)


def creak():
    # Timber sticks and slips: a run of ticks whose rate climbs and falls, ringing the hull's own tones.
    n = R * 20; x = np.zeros(n)
    for at in (1.1, 4.6, 6.0, 10.4, 13.9, 15.1, 18.2):
        length = rng.uniform(.5, 1.25); base = rng.uniform(26, 46); tones = rng.uniform(.85, 1.2) * np.array([310, 545, 880, 1430])
        u = 0.0; loud = rng.uniform(.45, 1)
        while u < length:
            s = u / length; m = int(R * .05); k = np.arange(m) / R
            ping = sum(np.sin(2 * np.pi * f * (1 + .10 * s) * k) * np.exp(-k * d) * a for f, d, a in zip(tones, (70, 95, 140, 210), (1, .7, .4, .2)))
            i = (int(R * (at + u)) + np.arange(m)) % n
            x[i] += ping * loud * np.sin(np.pi * s) ** .7 * rng.uniform(.6, 1)
            u += rng.uniform(.75, 1.25) / (base * (1 + 1.5 * np.sin(np.pi * s)))
    return x + noise(n, 80, 300, .8) * .012


for i in range(4): save(f"sea_crash_{i + 1}", crash(i), .92)
save("sea_bed", bed(), .55)
save("ship_creak", creak(), .6)
b = bed(); assert np.abs(b[:, 0] - b[:, -1]).max() < 6 * np.abs(np.diff(b)).std(), "the loop has a seam"
