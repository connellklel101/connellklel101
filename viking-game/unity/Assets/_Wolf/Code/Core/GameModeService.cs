using System;
using System.Collections.Generic;

namespace Wolf.Core
{
    /// <summary>Tech 3.6. Each mode decides the input map, camera rig, music state and telemetry code together.</summary>
    public enum GameMode { Explore, Ride, Punt, Skate, Combat, Stealth, ShieldWall, Dialogue, Cutscene, Investigation, MiniGame, Menu, Loading }

    /// <summary>A stack of modes: a bluff pushes Dialogue on Stealth, and popping it brings Stealth back.</summary>
    public sealed class GameModeService
    {
        readonly List<GameMode> _stack = new List<GameMode> { GameMode.Explore };
        readonly EventBus _bus;

        public GameModeService(EventBus bus) { _bus = bus; }

        public GameMode Current => _stack[_stack.Count - 1];
        public bool ChoiceMenuOpen { get; set; }
        public bool CaptureMouse(bool focused) => focused && !Has(GameMode.Menu) && !ChoiceMenuOpen;
        public int Depth => _stack.Count;
        public bool Has(GameMode mode) => _stack.Contains(mode);

        public void Push(GameMode mode)
        {
            var old = Current;
            _stack.Add(mode);
            if (old != mode) _bus.Raise(new ModeChanged(old, mode));
        }

        /// <summary>Pops the top mode, which must be <paramref name="expected"/>: a mismatch is a bug in the caller.</summary>
        public void Pop(GameMode expected)
        {
            if (_stack.Count == 1) throw new InvalidOperationException("cannot pop the base mode " + Current);
            if (Current != expected) throw new InvalidOperationException("popping " + expected + " but the top is " + Current);
            var old = Current;
            _stack.RemoveAt(_stack.Count - 1);
            if (old != Current) _bus.Raise(new ModeChanged(old, Current));
        }

        /// <summary>Replaces the whole stack (loading a save, a chapter change).</summary>
        public void Reset(GameMode baseMode)
        {
            var old = Current;
            _stack.Clear();
            _stack.Add(baseMode);
            if (old != baseMode) _bus.Raise(new ModeChanged(old, baseMode));
        }

        /// <summary>The telemetry type code of tech 3.6 (budget 7.1); null while loading, which is not counted.</summary>
        public static string TelemetryCode(GameMode m)
        {
            switch (m)
            {
                case GameMode.Combat: return "C";
                case GameMode.Stealth: return "S";
                case GameMode.ShieldWall: return "W";
                case GameMode.Dialogue: return "D";
                case GameMode.Cutscene: return "K";
                case GameMode.Investigation:
                case GameMode.MiniGame: return "I";
                case GameMode.Loading: return null;
                default: return "E";
            }
        }
    }
}
