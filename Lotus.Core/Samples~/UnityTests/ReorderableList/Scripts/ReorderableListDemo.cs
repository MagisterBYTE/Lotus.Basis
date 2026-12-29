using System;
using System.Collections.Generic;
using Lotus.Core.Inspector;
using UnityEngine;

namespace Lotus.Core.UnityTests
{
    /// <summary>
    /// Demo for Editor <c>CReorderableList</c> via <see cref="LotusReorderableAttribute"/>.
    /// Select this object in Inspector (Lotus custom MB editor draws the lists).
    /// </summary>
    public sealed class ReorderableListDemo : MonoBehaviour
    {
        [Serializable]
        public sealed class DemoEntry
        {
            public string Name = "Item";
            public int Value;
            public Color Tint = Color.white;
        }

        [Header("CReorderableList — simple string list")]
        [LotusReorderable(
            ItemsChangedMethodName = nameof(OnStringsChanged),
            ReorderItemChangedMethodName = nameof(OnStringsReordered))]
        [SerializeField]
        private List<string> _strings = new List<string> { "Alpha", "Beta", "Gamma" };

        [Header("CReorderableList — complex items (TitleFieldName)")]
        //[LotusReorderable(
        //    TitleFieldName = nameof(DemoEntry.Name),
        //    ItemsChangedMethodName = nameof(OnEntriesChanged),
        //    ReorderItemChangedMethodName = nameof(OnEntriesReordered),
        //    SortAscendingMethodName = nameof(SortEntriesAscending),
        //    SortDescendingMethodName = nameof(SortEntriesDescending))]
        [SerializeField]
        private List<DemoEntry> _entries = new List<DemoEntry>
        {
            new DemoEntry { Name = "Sword", Value = 10, Tint = Color.red },
            new DemoEntry { Name = "Shield", Value = 5, Tint = Color.blue },
            new DemoEntry { Name = "Potion", Value = 1, Tint = Color.green }
        };

        [Header("CReorderableList — ints")]
        [LotusReorderable(ItemsChangedMethodName = nameof(OnIntsChanged))]
        [SerializeField]
        private List<int> _scores = new List<int> { 100, 50, 25 };

        [SerializeField] private string _lastEvent = "—";

        public void OnStringsChanged()
        {
            LogEvent($"Strings changed, count={_strings.Count}");
        }

        public void OnStringsReordered(int oldIndex, int newIndex)
        {
            LogEvent($"Strings reordered {oldIndex} → {newIndex}");
        }

        public void OnEntriesChanged()
        {
            LogEvent($"Entries changed, count={_entries.Count}");
        }

        public void OnEntriesReordered(int oldIndex, int newIndex)
        {
            LogEvent($"Entries reordered {oldIndex} → {newIndex}");
        }

        public void SortEntriesAscending()
        {
            _entries.Sort((a, b) => string.CompareOrdinal(a.Name, b.Name));
            LogEvent("Entries sorted ascending by Name");
        }

        public void SortEntriesDescending()
        {
            _entries.Sort((a, b) => string.CompareOrdinal(b.Name, a.Name));
            LogEvent("Entries sorted descending by Name");
        }

        public void OnIntsChanged()
        {
            LogEvent($"Scores changed, count={_scores.Count}");
        }

        private void LogEvent(string message)
        {
            _lastEvent = message;
            Debug.Log($"[ReorderableListDemo] {message}", this);
        }
    }
}
