using System;

namespace Task1_MyList
{
    public class MyList<T>
    {
        private T[] _buffer;
        private int _size;
        private int _capacity;

        public MyList()
        {
            _capacity = 4;
            _size = 0;
            _buffer = new T[_capacity];
        }

        public MyList(int capacity)
        {
            if (capacity < 1)
                throw new ArgumentException("Вместимость должна быть не меньше 1.", nameof(capacity));

            _capacity = capacity;
            _size = 0;
            _buffer = new T[_capacity];
        }

        public MyList(int count, T defaultValue)
        {
            if (count < 0)
                throw new ArgumentException("Количество элементов не может быть отрицательным.", nameof(count));
            _capacity = count > 0 ? count : 4;
            _size = count;
            _buffer = new T[_capacity];

            for (int i = 0; i < count; i++)
            {
                _buffer[i] = defaultValue;
            }
        }

        public int Size => _size;

        public int Capacity
        {
            get => _capacity;
            set
            {
                if (value < 1)
                    throw new ArgumentException("Вместимость не может быть меньше 1.", nameof(value));

                if (value == _capacity)
                    return;

                T[] newBuffer = new T[value];
                int elementsToCopy = value < _size ? value : _size;

                for (int i = 0; i < elementsToCopy; i++)
                {
                    newBuffer[i] = _buffer[i];
                }
                _buffer = newBuffer;
                _capacity = value;
                _size = elementsToCopy;
            }
        }

        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= _size)
                    throw new IndexOutOfRangeException("Индекс выходит за пределы списка.");
                return _buffer[index];
            }
            set
            {
                if (index < 0 || index >= _size)
                    throw new IndexOutOfRangeException("Индекс выходит за пределы списка.");
                _buffer[index] = value;
            }
        }

        public void Add(T element)
        {
            if (_size == _capacity)
            {
                Resize(_capacity * 2);
            }

            _buffer[_size] = element;
            _size++;
        }

        public void Insert(int index, T element)
        {
            if (index < 0 || index > _size)
                throw new IndexOutOfRangeException("Индекс для вставки выходит за пределы списка.");
            if (_size == _capacity)
            {
                Resize(_capacity * 2);
            }
            for (int i = _size; i > index; i--)
            {
                _buffer[i] = _buffer[i - 1];
            }

            _buffer[index] = element;
            _size++;
        }

        public void Erase(int index)
        {
            if (index < 0 || index >= _size)
                throw new IndexOutOfRangeException("Индекс для удаления выходит за пределы списка.");
            for (int i = index; i < _size - 1; i++)
            {
                _buffer[i] = _buffer[i + 1];
            }

            _size--;
            _buffer[_size] = default!;
        }

        public bool Contains(T element)
        {
            return IndexOf(element) != -1;
        }

        public int IndexOf(T element)
        {
            for (int i = 0; i < _size; i++)
            {
                if (_buffer[i] == null && element == null)
                    return i;
                if (_buffer[i] != null && _buffer[i]!.Equals(element))
                    return i;
            }
            return -1;
        }

        public void Clear()
        {
            _capacity = 4;
            _size = 0;
            _buffer = new T[_capacity];
        }

        public void Reverse()
        {
            int left = 0;
            int right = _size - 1;

            while (left < right)
            {
                T temp = _buffer[left];
                _buffer[left] = _buffer[right];
                _buffer[right] = temp;

                left++;
                right--;
            }
        }

        public MyList<T> Filter(Predicate<T> condition)
        {
            if (condition == null)
                throw new ArgumentNullException(nameof(condition));

            MyList<T> result = new MyList<T>();
            for (int i = 0; i < _size; i++)
            {
                if (condition(_buffer[i]))
                {
                    result.Add(_buffer[i]);
                }
            }
            return result;
        }

        private void Resize(int newCapacity)
        {
            T[] newBuffer = new T[newCapacity];
            for (int i = 0; i < _size; i++)
            {
                newBuffer[i] = _buffer[i];
            }
            _buffer = newBuffer;
            _capacity = newCapacity;
        }

        public override string ToString()
        {
            if (_size == 0) return "[]";
            
            string[] items = new string[_size];
            for (int i = 0; i < _size; i++)
            {
                items[i] = _buffer[i]?.ToString() ?? "null";
            }
            return $"[{string.Join(", ", items)}]";
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            MyList<int> health = new MyList<int>(5, 100);
            Console.WriteLine($"health: {health}, Size={health.Size}, Capacity={health.Capacity}");
            health[2] = 75;
            Console.WriteLine($"health: {health}");
            health.Add(50);
            Console.WriteLine($"health: {health}, Size={health.Size}, Capacity={health.Capacity}");
            health.Insert(0, 200);
            Console.WriteLine($"health: {health}, Size={health.Size}");
            health.Erase(3);
            Console.WriteLine($"health: {health}, Size={health.Size}");
            Console.WriteLine(health.Contains(100));
            Console.WriteLine(health.IndexOf(50));
            Console.WriteLine(health.IndexOf(999));
            var wounded = health.Filter(hp => hp < 100);
            Console.WriteLine($"wounded: {wounded}, Size={wounded.Size}");
            health.Reverse();
            Console.WriteLine($"health: {health}");
            health.Clear();
            Console.WriteLine($"health: {health}, Size={health.Size}, Capacity={health.Capacity}");
        }
    }
}