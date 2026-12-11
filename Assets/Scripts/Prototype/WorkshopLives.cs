using System;
using UnityEngine;

[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("ScrewPuzzle.Tests.EditMode")]

namespace ScrewPuzzle
{
    /// <summary>Shared, persisted lives. Recovery uses UTC so it also works while the app is closed.</summary>
    public static class WorkshopLives
    {
        public const string Key = "ScrewPuzzle.Workshop.Lives.v1";
        public const int MaxLives = 5;
        public const int RefillSeconds = 15 * 60;
        internal static Func<long> UtcNow = () => DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        [Serializable] private sealed class Data
        {
            public int count = MaxLives;
            public long nextLifeUtc;
            public string lastLoss;
        }

        public static int Count => Refresh().count;
        public static int SecondsUntilNextLife
        {
            get
            {
                var data = Refresh();
                return data.count == MaxLives ? 0 : (int)Math.Min(int.MaxValue, Math.Max(0L, data.nextLifeUtc - UtcNow()));
            }
        }

        private static Data Refresh()
        {
            Data data = null;
            bool changed = false;
            if (PlayerPrefs.HasKey(Key))
            {
                try { data = JsonUtility.FromJson<Data>(PlayerPrefs.GetString(Key)); }
                catch (ArgumentException) { }
            }
            if (data == null) { data = new Data(); changed = true; }
            int clamped = Mathf.Clamp(data.count, 0, MaxLives);
            changed |= clamped != data.count;
            data.count = clamped;
            long now = UtcNow();
            if (data.count == MaxLives)
            {
                changed |= data.nextLifeUtc != 0;
                data.nextLifeUtc = 0;
            }
            else if (data.nextLifeUtc <= 0)
            {
                data.nextLifeUtc = now + RefillSeconds;
                changed = true;
            }
            else if (now >= data.nextLifeUtc)
            {
                long recovered = Math.Min(MaxLives - data.count, 1L + (now - data.nextLifeUtc) / RefillSeconds);
                data.count += (int)recovered;
                data.nextLifeUtc = data.count == MaxLives ? 0 : data.nextLifeUtc + recovered * RefillSeconds;
                changed = true;
            }
            if (changed) Save(data);
            return data;
        }

        internal static void RecordLoss(string attemptId, string boardId)
        {
            var data = Refresh();
            if (data.lastLoss != attemptId)
            {
                if (data.count == MaxLives) data.nextLifeUtc = UtcNow() + RefillSeconds;
                data.count = Mathf.Clamp(data.count - 1, 0, MaxLives);
                data.lastLoss = attemptId;
            }
            // Persist the loss and remove its resumable run in the same PlayerPrefs save.
            if (!string.IsNullOrEmpty(boardId)) PlayerPrefs.DeleteKey(WorkshopRunSave.Key(boardId));
            Save(data);
        }

        private static void Save(Data data)
        {
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }
    }
}
