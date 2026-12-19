using System;
using System.Collections.Generic;

namespace Wolf.Core
{
    /// <summary>
    /// The service registry (tech 3.4): filled by <see cref="GameBootstrap"/> and level installers, read once in Awake.
    /// No DI framework; Unity 7 resets its statics on entering play mode.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public static partial class Services
    {
        static readonly Dictionary<Type, object> _map = new Dictionary<Type, object>();

        public static void Register<T>(T instance) where T : class
        {
            if (instance == null) throw new ArgumentNullException(nameof(instance));
            _map[typeof(T)] = instance;
        }

        public static void Unregister<T>(T instance) where T : class
        {
            if (_map.TryGetValue(typeof(T), out var o) && ReferenceEquals(o, instance)) _map.Remove(typeof(T));
        }

        public static T Get<T>() where T : class
        {
            if (_map.TryGetValue(typeof(T), out var o)) return (T)o;
            throw new InvalidOperationException("No " + typeof(T).Name + " registered: was GameBootstrap run?");
        }

        public static bool TryGet<T>(out T service) where T : class
        {
            service = _map.TryGetValue(typeof(T), out var o) ? (T)o : null;
            return service != null;
        }

        public static bool Has<T>() where T : class => _map.ContainsKey(typeof(T));

        /// <summary>Drops every service (a new session, or a test's tear-down).</summary>
        public static void Clear() => _map.Clear();

        /// <summary>The bus every system shares; there is always one.</summary>
        public static EventBus Events => TryGet<EventBus>(out var bus) ? bus : RegisterBus();

        static EventBus RegisterBus()
        {
            var bus = new EventBus();
            Register(bus);
            return bus;
        }
    }
}
