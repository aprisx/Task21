using System;
using System.Collections.Generic;

namespace MyHashMap21

{
    public class MyHashMap<K, V>
    {
        public sealed class Entry
        {
            public K Key { get; set; }
            public V Value { get; set; }
            public Entry Next { get; set; }

            public Entry(K key, V value, Entry next = null)
            {
                Key = key;
                Value = value;
                Next = next;
            }

            public override string ToString()
            {
                return $"[{Key}={Value}]";
            }
        }

        private Entry[] table;
        private int _size;
        private readonly float loadFactor;
        private int threshold;

        public MyHashMap() : this(16, 0.75f)
        {
        }

        public MyHashMap(int initialCapacity) : this(initialCapacity, 0.75f)
        {
        }

        public MyHashMap(int initialCapacity, float loadFactor)
        {
            if (initialCapacity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(initialCapacity), "Начальная ёмкость должна быть больше 0.");
            }

            if (loadFactor <= 0 || float.IsNaN(loadFactor) || float.IsInfinity(loadFactor))
            {
                throw new ArgumentOutOfRangeException(nameof(loadFactor), "Коэффициент загрузки должен быть положительным числом.");
            }

            table = new Entry[NormalizeCapacity(initialCapacity)];
            this.loadFactor = loadFactor;
            threshold = Math.Max(1, (int)(table.Length * this.loadFactor));
            _size = 0;
        }

        public void Clear()
        {
            table = new Entry[table.Length];
            _size = 0;
            threshold = Math.Max(1, (int)(table.Length * loadFactor));
        }

        public bool containsKey(K key)
        {
            ValidateKey(key);
            int index = GetIndex(key, table.Length);
            Entry current = table[index];

            while (current != null)
            {
                if (KeysEqual(current.Key, key))
                {
                    return true;
                }

                current = current.Next;
            }

            return false;
        }

        public bool containsValue(V value)
        {
            EqualityComparer<V> comparer = EqualityComparer<V>.Default;

            for (int i = 0; i < table.Length; i++)
            {
                Entry current = table[i];

                while (current != null)
                {
                    if (comparer.Equals(current.Value, value))
                    {
                        return true;
                    }

                    current = current.Next;
                }
            }

            return false;
        }

        public List<Entry> entrySet()
        {
            List<Entry> entries = new List<Entry>();

            for (int i = 0; i < table.Length; i++)
            {
                Entry current = table[i];

                while (current != null)
                {
                    entries.Add(new Entry(current.Key, current.Value));
                    current = current.Next;
                }
            }

            return entries;
        }

        public V get(K key)
        {
            ValidateKey(key);
            int index = GetIndex(key, table.Length);
            Entry current = table[index];

            while (current != null)
            {
                if (KeysEqual(current.Key, key))
                {
                    return current.Value;
                }

                current = current.Next;
            }
            return default;
        }

        public bool isEmpty()
        {
            return _size == 0;
        }

        public List<K> keySet()
        {
            List<K> keys = new List<K>();

            for (int i = 0; i < table.Length; i++)
            {
                Entry current = table[i];

                while (current != null)
                {
                    keys.Add(current.Key);
                    current = current.Next;
                }
            }

            return keys;
        }

        public V put(K key, V value)
        {
            ValidateKey(key);

            if (_size + 1 > threshold)
            {
                Resize();
            }

            int index = GetIndex(key, table.Length);
            Entry current = table[index];

            while (current != null)
            {
                if (KeysEqual(current.Key, key))
                {
                    V oldValue = current.Value;
                    current.Value = value;
                    return oldValue;
                }

                current = current.Next;
            }

            table[index] = new Entry(key, value, table[index]);
            _size++;
            return default;
        }

        public V remove(K key)
        {
            ValidateKey(key);
            int index = GetIndex(key, table.Length);
            Entry current = table[index];
            Entry previous = null;

            while (current != null)
            {
                if (KeysEqual(current.Key, key))
                {
                    if (previous == null)
                    {
                        table[index] = current.Next;
                    }
                    else
                    {
                        previous.Next = current.Next;
                    }

                    _size--;
                    return current.Value;
                }

                previous = current;
                current = current.Next;
            }

            return default;
        }

        public int size()
        {
            return _size;
        }

        private void Resize()
        {
            Entry[] oldTable = table;
            Entry[] newTable = new Entry[oldTable.Length * 2];

            for (int i = 0; i < oldTable.Length; i++)
            {
                Entry current = oldTable[i];

                while (current != null)
                {
                    Entry next = current.Next;
                    int newIndex = GetIndex(current.Key, newTable.Length);
                    current.Next = newTable[newIndex];
                    newTable[newIndex] = current;
                    current = next;
                }
            }

            table = newTable;
            threshold = Math.Max(1, (int)(table.Length * loadFactor));
        }

        private int NormalizeCapacity(int capacity)
        {
            int result = 1;

            while (result < capacity)
            {
                result <<= 1;
            }

            return result;
        }

        private int GetIndex(K key, int length)
        {
            int hash = key.GetHashCode() & 0x7fffffff;
            return hash % length;
        }

        private void ValidateKey(K key)
        {
            if (key == null)
            {
                throw new ArgumentNullException(nameof(key), "Null-ключи запрещены.");
            }
        }

        private bool KeysEqual(K first, K second)
        {
            return EqualityComparer<K>.Default.Equals(first, second);
        }
    }
}