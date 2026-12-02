using System.Buffers;
using System.Collections;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommunityToolkit.Diagnostics;
using CommunityToolkit.HighPerformance;
using Primary.Collections.Display;

namespace Primary.Collections
{
    [DebuggerTypeProxy(typeof(RentedSwapAndPopListDebugView<>))]
    public record struct RentedSwapAndPopList<T> : IDisposable, IList<T>, IReadOnlyList<T>, IEnumerable<T>
    {
        private readonly ArrayPool<T> _sourcePool;
        private bool _clearOnReturn;

        private int _version;

        private T[] _array;

        private int _count;

        public RentedSwapAndPopList(ArrayPool<T> sourcePool, int initialCapacity = 0)
        {
            Guard.IsGreaterThanOrEqualTo(initialCapacity, 0);

            _sourcePool = sourcePool;
            _clearOnReturn = RuntimeHelpers.IsReferenceOrContainsReferences<T>();

            _version = 0;

            _array = initialCapacity > 0 ? _sourcePool.Rent(initialCapacity) : [];

            _count = 0;
        }

        public RentedSwapAndPopList() : this(ArrayPool<T>.Shared, 0)
        {

        }

        public RentedSwapAndPopList(int initialCapacity = 0) : this(ArrayPool<T>.Shared, initialCapacity)
        {

        }

        public void Dispose()
        {
            if (_array != Array.Empty<T>())
            {
                if (_array != null)
                {
                    if (_clearOnReturn)
                        Array.Clear(_array, 0, _count);
                    _sourcePool?.Return(_array);
                }

                _array = Array.Empty<T>();
            }

            _count = 0;
        }

        private void ResizeArrayAtLeast(int minNewLength)
        {
            int newLength = Math.Min(_array.Length * 2, 16);
            while (newLength < minNewLength) newLength *= 2;
            _sourcePool.Resize(ref _array, newLength, _clearOnReturn);
        }

        public void EnsureCapacity(int capacity)
        {
            if (_array.Length < capacity)
            {
                ResizeArrayAtLeast(capacity);
            }
        }

        public readonly int IndexOf(T item)
        {
            return Array.IndexOf(_array, item, 0, _count);
        }

        public void Insert(int index, T item)
        {
            if (index == _count)
            {
                Add(item);
                return;
            }

            Guard.IsInRange(index, 0, _count);

            if (_count == _array.Length)
            {
                ResizeArrayAtLeast(_count + 1);
            }

            Array.Copy(_array, index, _array, index + 1, _count - index);
            _array[index] = item;

            ++_count;
        }

        public void RemoveAt(int index)
        {
            Guard.IsInRange(index, 0, _count);

            if (index != --_count)
            {
                _array[index] = _array[_count];

                if (_clearOnReturn)
                    Array.Clear(_array, _count, 1);
            }
            else
            {
                if (_clearOnReturn)
                    Array.Clear(_array, index, 1);
            }
        }

        public void Add(T item)
        {
            if (_count == _array.Length)
            {
                ResizeArrayAtLeast(_count + 1);
            }

            _array[_count++] = item;
        }

        public void AddRange(ReadOnlySpan<T> items)
        {
            if (items.IsEmpty)
                return;

            if (_count + items.Length >= _array.Length)
            {
                ResizeArrayAtLeast(_count + items.Length);
            }

            items.CopyTo(_array.AsSpan(_count));
            _count += items.Length;
        }

        public void Clear()
        {
            Array.Clear(_array);

            _count = 0;
        }

        public readonly bool Contains(T item)
        {
            return _array.AsSpan(0, _count).Contains(item);
        }

        public readonly void CopyTo(T[] array, int arrayIndex)
        {
            Guard.IsInRange(arrayIndex, 0, _count);
            _array.AsSpan(arrayIndex, _count - arrayIndex).CopyTo(array);
        }

        public readonly void CopyTo(Span<T> span, int spanIndex)
        {
            Guard.IsInRange(spanIndex, 0, _count);
            _array.AsSpan(spanIndex, _count - spanIndex).CopyTo(span);
        }

        public bool Remove(T item)
        {
            int index = Array.IndexOf(_array, item, 0, _count);
            if (index == -1)
                return false;

            RemoveAt(index);
            return true;
        }

        public Enumerator GetEnumerator()
        {
            return new Enumerator(ref this);
        }

        IEnumerator<T> IEnumerable<T>.GetEnumerator()
        {
            return new Enumerator(ref this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public readonly Span<T> AsSpan() => _array.AsSpan(0, _count);
        public readonly Span<T> AsSpan(int start, int length)
        {
            Guard.IsInRange(start, 0, _count);
            Guard.IsInRange(length, 0, _count - start);

            return _array.AsSpan(start, length);
        }

        public readonly T[] ToArray() => _array.AsSpan(0, _count).ToArray();
        public readonly T[] ToArray(int start, int length) => _array.AsSpan(start, length).ToArray();

        public readonly ref T DangerousGetReference()
        {
            return ref _array.DangerousGetReference();
        }

        public readonly ref T DangerousGetReferenceAt(int i)
        {
            return ref _array.DangerousGetReferenceAt(i);
        }

        T IList<T>.this[int index]
        {
            readonly get
            {
                Guard.IsInRange(index, 0, _count);
                return _array[index];
            }
            set
            {
                Guard.IsInRange(index, 0, _count);
                _array[index] = value;
            }
        }

        readonly T IReadOnlyList<T>.this[int index]
        {
            get
            {
                Guard.IsInRange(index, 0, _count);
                return _array[index];
            }
        }

        public ref T this[int index]
        {
            get
            {
                Guard.IsInRange(index, 0, _count);
                return ref _array[index];
            }
        }

        public readonly int Count => _count;
        public readonly int Capacity => _array.Length;

        public readonly bool IsReadOnly => false;

        public readonly bool IsEmpty => _count == 0;

        public readonly ArrayPool<T> SourcePool => _sourcePool;
        public bool ClearOnReturn { readonly get => _clearOnReturn; set => _clearOnReturn = value; }

        public readonly T[] BackingArray => _array;

        public struct Enumerator : IEnumerator<T>
        {
            private readonly T[] _array;
            private readonly int _count;

            private readonly int _version;

            private int _index;
            private T? _current;

            public Enumerator(ref RentedSwapAndPopList<T> list)
            {
                _array = list._array;
                _count = list._count;

                _version = list._version;

                _index = 0;
                _current = default;
            }

            public void Dispose()
            {
            }

            public bool MoveNext()
            {
                //Guard.Equals(_list._version, _version);

                if (_index < _count)
                {
                    _current = _array[_index];
                    ++_index;
                    return true;
                }

                _current = default;
                _index = -1;
                return false;
            }

            public void Reset()
            {
                //Guard.Equals(_list._version, _version);

                _index = 0;
                _current = default;
            }

            public readonly T Current => _current!;
            readonly object? IEnumerator.Current
            {
                get
                {
                    Guard.IsGreaterThan(_index, 0);
                    return _current;
                }
            }
        }
    }
}
