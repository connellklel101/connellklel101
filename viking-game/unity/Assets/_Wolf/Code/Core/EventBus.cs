using System;
using System.Collections.Generic;

namespace Wolf.Core
{
    /// <summary>
    /// A typed event bus (tech 3.5). Events are small readonly structs passed by <c>in</c>, so raising one allocates
    /// nothing. Subscribing returns a handle; dispose it to stop listening. A listener added or removed while an
    /// event is being raised takes effect from the next raise.
    /// </summary>
    public sealed class EventBus
    {
        abstract class Channel { }

        sealed class Channel<T> : Channel where T : struct
        {
            public readonly List<Listener<T>> Listeners = new List<Listener<T>>();
            public int Raising;
            public bool Dirty;
        }

        public delegate void Listener<T>(in T e) where T : struct;

        readonly Dictionary<Type, Channel> _channels = new Dictionary<Type, Channel>();

        Channel<T> Of<T>() where T : struct
        {
            if (_channels.TryGetValue(typeof(T), out var c)) return (Channel<T>)c;
            var made = new Channel<T>();
            _channels[typeof(T)] = made;
            return made;
        }

        public IDisposable Subscribe<T>(Listener<T> listener) where T : struct
        {
            if (listener == null) throw new ArgumentNullException(nameof(listener));
            var c = Of<T>();
            if (c.Raising > 0) c.Dirty = true;
            c.Listeners.Add(listener);
            return new Subscription<T>(this, listener);
        }

        public void Raise<T>(in T e) where T : struct
        {
            if (!_channels.TryGetValue(typeof(T), out var raw)) return;
            var c = (Channel<T>)raw;
            int count = c.Listeners.Count; // listeners added during this raise wait for the next one
            c.Raising++;
            try
            {
                for (int i = 0; i < count && i < c.Listeners.Count; i++)
                {
                    var l = c.Listeners[i];
                    if (l == null) continue;
                    try { l(in e); }
                    catch (Exception ex) { UnityEngine.Debug.LogException(ex); } // one bad listener never stops the rest
                }
            }
            finally
            {
                if (--c.Raising == 0 && c.Dirty)
                {
                    c.Listeners.RemoveAll(x => x == null);
                    c.Dirty = false;
                }
            }
        }

        void Remove<T>(Listener<T> listener) where T : struct
        {
            if (!_channels.TryGetValue(typeof(T), out var raw)) return;
            var c = (Channel<T>)raw;
            int i = c.Listeners.IndexOf(listener);
            if (i < 0) return;
            if (c.Raising > 0) { c.Listeners[i] = null; c.Dirty = true; }
            else c.Listeners.RemoveAt(i);
        }

        public int ListenerCount<T>() where T : struct =>
            _channels.TryGetValue(typeof(T), out var raw) ? ((Channel<T>)raw).Listeners.FindAll(x => x != null).Count : 0;

        sealed class Subscription<T> : IDisposable where T : struct
        {
            EventBus _bus;
            readonly Listener<T> _listener;
            public Subscription(EventBus bus, Listener<T> listener) { _bus = bus; _listener = listener; }
            public void Dispose()
            {
                _bus?.Remove(_listener);
                _bus = null;
            }
        }
    }
}
