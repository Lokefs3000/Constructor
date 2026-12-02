using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;
using CommunityToolkit.HighPerformance;
using Primary.Collections.Display;

namespace Primary.Collections
{
    [DebuggerTypeProxy(typeof(CircularBufferDebugView<>))]
    public sealed class CircularBuffer<T> : IEnumerable<T>, IReadOnlyCollection<T>
    {
        private T[] _array;
        private int _size;

        private int _version;

        // <Front> -------- <Back>
        private int _end;
        private int _start;

        public CircularBuffer(int initialSize)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(initialSize);

            _array = initialSize == 0 ? Array.Empty<T>() : new T[initialSize];
            _size = 0;

            _version = 0;

            _start = 0;
            _end = 0;
        }

        public void EnsureCapacity(int newCapacity)
        {
            if (_array.Length < newCapacity)
            {
                int actualNewCapacity = Math.Max(_array.Length * 2, 16);
                while (actualNewCapacity < newCapacity) actualNewCapacity *= 2;

                int offsetToMiddle = actualNewCapacity / 2;

                int startOffset = offsetToMiddle - _size / 2;

                T[] newArray = new T[actualNewCapacity];
                if (_size > 0)
                {
                    if (_end < _start)
                    {
                        Array.Copy(_array, _start, newArray, startOffset, _array.Length - _start);

                        if (_end > 0)
                        {
                            Array.Copy(_array, 0, newArray, startOffset + (_array.Length - _start), _end + 1);
                        }
                    }
                    else if (_end == _start)
                    {
                        Array.Copy(_array, _start, newArray, startOffset, _array.Length - _start);
                        Array.Copy(_array, 0, newArray, startOffset - _end, _array.Length - _start);
                    }
                    else
                    {
                        Array.Copy(_array, _start, newArray, startOffset, _size);
                    }

                    _start = startOffset;
                    _end = _start + _size;
                }

                _array = newArray;

                ++_version;
            }
        }

        public void Clear()
        {
            _start = 0;
            _end = 0;

            _size = 0;

            ++_version;

            if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
                Array.Clear(_array);
        }

        public void PushFront(T item)
        {
            _array[_start--] = item;
            if (_start < 0)
                _start = _array.Length - 1;

            ++_version;

            if (_size == _array.Length)
                _end = _start;
            else
                ++_size;
        }

        public void PushBack(T item)
        {
            _array[_end++] = item;
            if (_end == _array.Length)
                _end = 0;

            ++_version;

            if (_size == _array.Length)
                _start = _end;
            else
                ++_size;
        }

        public T PopFront()
        {
            ArgumentOutOfRangeException.ThrowIfZero(_size);

            ++_version;
            --_size;

            if (++_start >= _array.Length)
                _start = 0;

            if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
            {
                (T item, _array[_start]) = (_array[_start], default!);
                return item;
            }
            else
            {
                T item = _array[_start++];
                return item;
            }
        }

        public T PopBack()
        {
            ArgumentOutOfRangeException.ThrowIfZero(_size);

            ++_version;
            --_size;

            if (--_end < 0)
                _end = _array.Length - 1;

            if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
            {
                (T item, _array[_end]) = (_array[_end], default!);
                return item;
            }
            else
            {
                T item = _array[_end];
                return item;
            }
        }

        public T Front()
        {
            ArgumentOutOfRangeException.ThrowIfZero(_size);
            return _array[_start == _array.Length - 1 ? 0 : _start + 1];
        }

        public T Back()
        {
            ArgumentOutOfRangeException.ThrowIfZero(_size);
            return _array[(_end == 0 ? _array.Length : _end) - 1];
        }

        public bool TryGetFront([MaybeNullWhen(false)] out T? item)
        {
            if (_size > 0)
            {
                item = _array[_start == _array.Length - 1 ? 0 : _start + 1];
                return true;
            }

            item = default;
            return false;
        }

        public bool TryGetBack([MaybeNullWhen(false)] out T? item)
        {
            if (_size > 0)
            {
                item = _array[(_end == 0 ? _array.Length : _end) - 1];
                return true;
            }

            item = default;
            return false;
        }

        private int GetInternalIndex(int index)
        {
            return _end <= _start ? (_start + index) % _array.Length : _start + index;
        }

        public Span<T> AsSpan() => _array.AsSpan();

        // TODO: consider using ArraySegment<T> and yield return instead of a custom enumerator?
        public IEnumerator<T> GetEnumerator() => new Enumerator(this);
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public ref T this[int index]
        {
            get
            {
                ArgumentOutOfRangeException.ThrowIfGreaterThan((uint)index, (uint)_size);
                return ref _array.DangerousGetReferenceAt(GetInternalIndex(index));
            }
        }

        public int Count => _size;
        public int Capacity => _array.Length;

        public int Tail => _start;
        public int Head => _end;

        public bool IsEmpty => _size == 0;
        public bool IsFull => _size == _array.Length;

        public struct Enumerator : IEnumerator<T>
        {
            private readonly CircularBuffer<T> _buffer;

            private readonly int _version;
            private int _index;

            private T? _current;

            public Enumerator(CircularBuffer<T> buffer)
            {
                _buffer = buffer;

                _version = buffer._version;
                _index = buffer._start;

                _current = default;
            }

            public void Reset()
            {
                if (_version != _buffer._version)
                    throw new InvalidOperationException("Collection was modified outside of the enumerator");

                _index = _buffer._start;
                _current = default;
            }

            public void Dispose()
            {
            }

            public bool MoveNext()
            {
                if (_version != _buffer._version)
                    throw new InvalidOperationException("Collection was modified outside of the enumerator");
                if (_index == -1)
                {
                    _current = default;
                    return false;
                }

                _current = _buffer._array[_index++];

                if ((_index %= _buffer._array.Length) == _buffer._end)
                {
                    _index = -1;
                }

                return true;
            }

            public T Current => _current!;
            object IEnumerator.Current => _current!;
        }
    }
}
