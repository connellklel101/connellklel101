using System;

namespace Wolf.Story.Bot
{
    /// <summary>xorshift64*: small, fast and the same on every platform for a given seed.</summary>
    public sealed class XorShiftRandom : IRandom
    {
        ulong _s;

        public XorShiftRandom(ulong seed) { _s = seed != 0 ? seed : 0x9E3779B97F4A7C15UL; }

        public ulong NextUInt64()
        {
            _s ^= _s >> 12;
            _s ^= _s << 25;
            _s ^= _s >> 27;
            return _s * 0x2545F4914F6CDD1DUL;
        }

        public int Next(int maxExclusive)
        {
            if (maxExclusive <= 0) throw new ArgumentOutOfRangeException(nameof(maxExclusive));
            return (int)(NextUInt64() % (ulong)maxExclusive);
        }
    }
}
