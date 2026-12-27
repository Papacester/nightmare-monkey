using MelonLoader;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;

namespace Narcopelago
{
    /// <summary>
    /// Logs frames slow enough to feel like a hitch, and how much of each one this mod used.
    /// If the mod's share is small, the time went to the game itself, MelonLoader, or another mod.
    /// Main thread only.
    /// </summary>
    public static class NarcopelagoPerf
    {
        private const double SLOW_FRAME_MS = 50;
        private const float MIN_SECONDS_BETWEEN_LOGS = 0.25f;
        private const float SCENE_LOAD_GRACE_SECONDS = 10f;
        private const int MAX_LOGS_PER_SCENE = 200;

        private static readonly Dictionary<string, long> _ticks = new Dictionary<string, long>();
        private static int _depth;
        private static bool _inGameScene;
        private static float _nextLogTime;
        private static int _logCount;

        /// <summary>Ends a measurement when disposed.</summary>
        public readonly struct Scope : IDisposable
        {
            private readonly string _name;
            private readonly long _start;

            internal Scope(string name)
            {
                _name = name;
                _start = Stopwatch.GetTimestamp();
                _depth++;
            }

            public void Dispose()
            {
                // Nested work is already part of the outer measurement
                if (--_depth > 0) return;

                _ticks.TryGetValue(_name, out long total);
                _ticks[_name] = total + Stopwatch.GetTimestamp() - _start;
            }
        }

        /// <summary>Measures mod work until the returned value is disposed.</summary>
        public static Scope Track(string name)
        {
            return new Scope(name);
        }

        public static void SetInGameScene(bool inGame)
        {
            _inGameScene = inGame;
            _nextLogTime = Time.unscaledTime + SCENE_LOAD_GRACE_SECONDS;
            _logCount = 0;
        }

        /// <summary>Reports the previous frame if it was slow. Call once at the start of OnUpdate.</summary>
        public static void BeginFrame()
        {
            double frameMs = Time.unscaledDeltaTime * 1000.0;

            if (_inGameScene && frameMs >= SLOW_FRAME_MS && _logCount < MAX_LOGS_PER_SCENE && Time.unscaledTime >= _nextLogTime)
            {
                _nextLogTime = Time.unscaledTime + MIN_SECONDS_BETWEEN_LOGS;
                _logCount++;

                double msPerTick = 1000.0 / Stopwatch.Frequency;
                var top = _ticks.Where(t => t.Value * msPerTick >= 0.5)
                                .OrderByDescending(t => t.Value)
                                .Take(4)
                                .Select(t => $"{t.Key} {t.Value * msPerTick:F1}");
                string details = string.Join(", ", top);
                MelonLogger.Msg($"[Perf] Slow frame: {frameMs:F0} ms, of which this mod used {_ticks.Values.Sum() * msPerTick:F1} ms" +
                                (details.Length > 0 ? $" ({details})" : ""));
            }

            _ticks.Clear();
        }
    }
}
