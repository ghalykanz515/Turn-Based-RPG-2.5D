using System.Collections.Generic;
using UnityEngine;

namespace RPGTest.Core
{
    /// <summary>
    /// The only place that sets Time.timeScale. Each system (QTE slow-mo, parry
    /// freeze, pause menu) asks for a scale with its own key; the slowest request wins,
    /// and releasing one request never cancels another (e.g. unpausing during a QTE
    /// keeps the QTE slow-mo).
    /// </summary>
    public static class TimeScaleController
    {
        private static readonly Dictionary<object, float> requests = new Dictionary<object, float>();

        public static void Request(object owner, float scale)
        {
            if (owner == null) return;
            requests[owner] = Mathf.Max(0f, scale);
            Apply();
        }

        public static void Release(object owner)
        {
            if (owner != null && requests.Remove(owner)) Apply();
        }

        /// <summary>Drops every request (called on scene load so nothing stays slowed down).</summary>
        public static void ClearAll()
        {
            requests.Clear();
            Apply();
        }

        private static void Apply()
        {
            float scale = 1f;
            foreach (float requested in requests.Values)
            {
                scale = Mathf.Min(scale, requested);
            }
            Time.timeScale = scale;
        }

        // Keeps things clean when Domain Reload is disabled in Enter Play Mode settings.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            requests.Clear();
        }
    }
}
