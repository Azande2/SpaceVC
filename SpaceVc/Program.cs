
using System;
using System.Collections;
using System.Collections.Generic;

namespace SpaceVC
{
    // --- Domain ---

    public enum ShipStatus { Active, Inactive, Maintenance }
    public enum MissionType { Research, Transport, Military, Communications }

    public sealed class Spaceship : IEquatable<Spaceship>
    {
        public string Name { get; }
        public string Model { get; }
        public int CrewCapacity { get; }
        public double MaxSpeed { get; } // e.g., km/s
        public ShipStatus Status { get; set; }
        public DateTime LaunchDate { get; }
        public MissionType MissionType { get; }

        public Spaceship(
            string name,
            string model,
            int crewCapacity,
            double maxSpeed,
            ShipStatus status,
            DateTime launchDate,
            MissionType missionType)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Model = model ?? throw new ArgumentNullException(nameof(model));
            CrewCapacity = crewCapacity;
            MaxSpeed = maxSpeed;
            Status = status;
            LaunchDate = launchDate;
            MissionType = missionType;
        }

        // Treat Name as the unique identifier for equality (simple fleet assumption).
        public bool Equals(Spaceship? other) =>
            other is not null && string.Equals(Name, other.Name, StringComparison.OrdinalIgnoreCase);

        public override bool Equals(object? obj) => Equals(obj as Spaceship);

        public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Name);

        public override string ToString() =>
            $"{Name} ({Model}) | Crew: {CrewCapacity}, Max: {MaxSpeed}, Status: {Status}, " +
            $"Launched: {LaunchDate:yyyy-MM-dd}, Mission: {MissionType}";
    }

    // --- Generic custom array ---

    public class CustomArray<T> : IEnumerable<T>
    {
        private const int DefaultCapacity = 4;
        private T[] _items;
        public int Count { get; private set; }
        public int Capacity => _items.Length;

        public CustomArray(int capacity = DefaultCapacity)
        {
            if (capacity < 0) throw new ArgumentOutOfRangeException(nameof(capacity));
            _items = capacity == 0 ? Array.Empty<T>() : new T[capacity];
        }

        public T this[int index]
        {
            get => (uint)index < (uint)Count ? _items[index] : throw new ArgumentOutOfRangeException(nameof(index));
            set
            {
                if ((uint)index >= (uint)Count) throw new ArgumentOutOfRangeException(nameof(index));
                _items[index] = value!;
            }
        }

        public void Add(T item)
        {
            EnsureCapacity(Count + 1);
            _items[Count++] = item;
        }

        public int IndexOf(T item) =>
            Array.IndexOf(_items, item, 0, Count);

        public bool Contains(T item) =>
            IndexOf(item) >= 0;

        public T? Find(Predicate<T> match)
        {
            if (match == null) throw new ArgumentNullException(nameof(match));
            for (int i = 0; i < Count; i++)
                if (match(_items[i])) return _items[i];
            return default;
        }

        public bool Remove(T item)
        {
            int idx = IndexOf(item);
            if (idx < 0) return false;
            RemoveAt(idx);
            return true;
        }

        public void RemoveAt(int index)
        {
            if ((uint)index >= (uint)Count) throw new ArgumentOutOfRangeException(nameof(index));
            int moveCount = Count - index - 1;
            if (moveCount > 0)
                Array.Copy(_items, index + 1, _items, index, moveCount);
            _items[--Count] = default!; // release reference
        }

        public void Clear()
        {
            Array.Clear(_items, 0, Count);
            Count = 0;
        }

        public T[] ToArray()
        {
            var result = new T[Count];
            Array.Copy(_items, result, Count);
            return result;
        }

        public void ForEach(Action<T> action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));
            for (int i = 0; i < Count; i++) action(_items[i]);
        }

        // Optional: manual resize of the *capacity* (not Count)
        public void Resize(int newCapacity)
        {
            if (newCapacity < Count)
                throw new ArgumentOutOfRangeException(nameof(newCapacity), "New capacity cannot be less than Count.");
            if (newCapacity == Capacity) return;
            var newItems = newCapacity == 0 ? Array.Empty<T>() : new T[newCapacity];
            if (Count > 0) Array.Copy(_items, newItems, Count);
            _items = newItems;
        }

        // Internal growth strategy (like List<T>)
        private void EnsureCapacity(int min)
        {
            if (Capacity >= min) return;
            int newCapacity = Capacity == 0 ? DefaultCapacity : Capacity * 2;
            if (newCapacity < min) newCapacity = min;
            Resize(newCapacity);
        }

        public override string ToString() => $"[{string.Join(", ", ToArray())}]";

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < Count; i++) yield return _items[i];
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    // --- Demo / Client ---

    public class Program
    {
        public static void Main()
        {
            var fleet = new CustomArray<Spaceship>();

            fleet.Add(new Spaceship(
                name: "Aquila",
                model: "AX-7",
                crewCapacity: 12,
                maxSpeed: 18.5,
                status: ShipStatus.Active,
                launchDate: new DateTime(2023, 7, 14),
                missionType: MissionType.Research));

            fleet.Add(new Spaceship("Orion", "OR-2", 6, 11.2, ShipStatus.Maintenance, new DateTime(2024, 3, 2), MissionType.Transport));
            fleet.Add(new Spaceship("Valkyrie", "VK-11", 20, 21.0, ShipStatus.Active, new DateTime(2022, 11, 5), MissionType.Military));

            Console.WriteLine("Initial Fleet:");
            fleet.ForEach(s => Console.WriteLine(" - " + s));

            // Search (by predicate)
            var found = fleet.Find(s => s.Name.Equals("Orion", StringComparison.OrdinalIgnoreCase));
            Console.WriteLine($"\nSearch for 'Orion': {(found is null ? "not found" : found.ToString())}");

            // Remove by value (uses Spaceship equality: Name)
            Console.WriteLine("\nRemoving 'Orion'...");
            fleet.Remove(new Spaceship("Orion", "ignored", 0, 0, ShipStatus.Inactive, DateTime.MinValue, MissionType.Transport));

            Console.WriteLine("\nFleet after removal:");
            fleet.ForEach(s => Console.WriteLine(" - " + s));

            // Optional: manual resize (increase capacity)
            Console.WriteLine($"\nCapacity before resize: {fleet.Capacity}, Count: {fleet.Count}");
            fleet.Resize(16);
            Console.WriteLine($"Capacity after resize:  {fleet.Capacity}, Count: {fleet.Count}");

            // Prove it's generic: works with int too
            var numbers = new CustomArray<int>();
            numbers.Add(42);
            numbers.Add(7);
            numbers.Add(13);
            Console.WriteLine($"\nNumbers: {numbers} (Contains 7? {numbers.Contains(7)})");
        }
    }
}
