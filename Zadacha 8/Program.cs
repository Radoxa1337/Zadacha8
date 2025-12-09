using System;
using System.Collections.Generic;

namespace Zadacha_6
{
    public class MyArrayList<T>
    {
        private T[] elementData;
        private int size;        

        public MyArrayList()
        {
            elementData = new T[10]; 
            size = 0;
        }

        public MyArrayList(T[] array)
        {
            if (array == null)
                throw new ArgumentNullException("Массив не может быть null");

            elementData = new T[array.Length];
            Array.Copy(array, elementData, array.Length);
            size = array.Length;
        }

        public MyArrayList(int capacity)
        {
            if (capacity < 0)
                throw new ArgumentException("Емкость не может быть отрицательной");

            elementData = new T[capacity];
            size = 0;
        }

        public void Add(T element)
        {
            if (size >= elementData.Length)
            {
                int newCapacity = elementData.Length + (elementData.Length / 2) + 1;
                T[] newArray = new T[newCapacity];
                Array.Copy(elementData, newArray, size);
                elementData = newArray;
            }

            elementData[size] = element;
            size++;
        }

        public void AddAll(T[] array)
        {
            if (array == null)
                throw new ArgumentNullException("Массив не может быть null");

            foreach (T item in array)
            {
                Add(item);
            }
        }

        public void Clear()
        {
            for (int i = 0; i < size; i++)
            {
                elementData[i] = default(T);
            }
            size = 0;
        }

        public bool Contains(T element)
        {
            for (int i = 0; i < size; i++)
            {
                if (EqualityComparer<T>.Default.Equals(elementData[i], element))
                    return true;
            }
            return false;
        }

        public bool ContainsAll(T[] array)
        {
            if (array == null)
                throw new ArgumentNullException("Массив не может быть null");

            foreach (T item in array)
            {
                if (!Contains(item))
                    return false;
            }
            return true;
        }

        public bool IsEmpty()
        {
            return size == 0;
        }

        public bool Remove(T element)
        {
            for (int i = 0; i < size; i++)
            {
                if (EqualityComparer<T>.Default.Equals(elementData[i], element))
                {
                    for (int j = i; j < size - 1; j++)
                    {
                        elementData[j] = elementData[j + 1];
                    }
                    elementData[size - 1] = default(T);
                    size--;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveAll(T[] array)
        {
            if (array == null)
                throw new ArgumentNullException("Массив не может быть null");

            bool modified = false;
            foreach (T item in array)
            {
                if (Remove(item))
                    modified = true;
            }
            return modified;
        }

        public bool RetainAll(T[] array)
        {
            if (array == null)
                throw new ArgumentNullException("Массив не может быть null");

            HashSet<T> retainSet = new HashSet<T>(array);
            int newSize = 0;

            for (int i = 0; i < size; i++)
            {
                if (retainSet.Contains(elementData[i]))
                {
                    elementData[newSize] = elementData[i];
                    newSize++;
                }
            }

            for (int i = newSize; i < size; i++)
            {
                elementData[i] = default(T);
            }

            bool modified = newSize != size;
            size = newSize;
            return modified;
        }

        public int Size()
        {
            return size;
        }

        public T[] ToArray()
        {
            T[] result = new T[size];
            Array.Copy(elementData, result, size);
            return result;
        }

        public T[] ToArray(T[] array)
        {
            if (array == null)
                return ToArray();

            if (array.Length < size)
                return ToArray();

            Array.Copy(elementData, array, size);
            if (array.Length > size)
                array[size] = default(T);

            return array;
        }

        public void Add(int index, T element)
        {
            if (index < 0 || index > size)
                throw new ArgumentOutOfRangeException("Неверный индекс");

            if (size >= elementData.Length)
            {
                int newCapacity = elementData.Length + (elementData.Length / 2) + 1;
                T[] newArray = new T[newCapacity];
                Array.Copy(elementData, newArray, size);
                elementData = newArray;
            }

            for (int i = size; i > index; i--)
            {
                elementData[i] = elementData[i - 1];
            }

            elementData[index] = element;
            size++;
        }

        public void AddAll(int index, T[] array)
        {
            if (index < 0 || index > size)
                throw new ArgumentOutOfRangeException("Неверный индекс");

            if (array == null)
                throw new ArgumentNullException("Массив не может быть null");

            int requiredCapacity = size + array.Length;
            if (requiredCapacity > elementData.Length)
            {
                int newCapacity = Math.Max(elementData.Length + (elementData.Length / 2) + 1, requiredCapacity);
                T[] newArray = new T[newCapacity];
                Array.Copy(elementData, newArray, index);
                elementData = newArray;
            }

            for (int i = size - 1; i >= index; i--)
            {
                elementData[i + array.Length] = elementData[i];
            }

            Array.Copy(array, 0, elementData, index, array.Length);
            size += array.Length;
        }

        public T Get(int index)
        {
            if (index < 0 || index >= size)
                throw new ArgumentOutOfRangeException("Неверный индекс");

            return elementData[index];
        }

        public int IndexOf(T element)
        {
            for (int i = 0; i < size; i++)
            {
                if (EqualityComparer<T>.Default.Equals(elementData[i], element))
                    return i;
            }
            return -1;
        }

        public int LastIndexOf(T element)
        {
            for (int i = size - 1; i >= 0; i--)
            {
                if (EqualityComparer<T>.Default.Equals(elementData[i], element))
                    return i;
            }
            return -1;
        }

        public T Remove(int index)
        {
            if (index < 0 || index >= size)
                throw new ArgumentOutOfRangeException("Неверный индекс");

            T removedElement = elementData[index];

            for (int i = index; i < size - 1; i++)
            {
                elementData[i] = elementData[i + 1];
            }

            elementData[size - 1] = default(T);
            size--;

            return removedElement;
        }

        public T Set(int index, T element)
        {
            if (index < 0 || index >= size)
                throw new ArgumentOutOfRangeException("Неверный индекс");

            T oldElement = elementData[index];
            elementData[index] = element;
            return oldElement;
        }

        public MyArrayList<T> SubList(int fromIndex, int toIndex)
        {
            if (fromIndex < 0 || toIndex > size || fromIndex > toIndex)
                throw new ArgumentOutOfRangeException("Неверные индексы");

            int subListSize = toIndex - fromIndex;
            T[] subArray = new T[subListSize];
            Array.Copy(elementData, fromIndex, subArray, 0, subListSize);
            return new MyArrayList<T>(subArray);
        }

        public void PrintList()
        {
            Console.Write("[");
            for (int i = 0; i < size; i++)
            {
                Console.Write(elementData[i]);
                if (i < size - 1)
                    Console.Write(", ");
            }
            Console.WriteLine("]");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("=== Тестирование MyArrayList ===");

                var list1 = new MyArrayList<int>();
                Console.WriteLine("1) Пустой список:");
                list1.PrintList();

                list1.Add(10);
                list1.Add(20);
                list1.Add(30);
                Console.WriteLine("2) После добавления 10, 20, 30:");
                list1.PrintList();

                list1.Add(1, 15);
                Console.WriteLine("3) После list1.Add(1, 15):");
                list1.PrintList();

                int[] numbers = { 1, 2, 3, 4, 5 };
                var list2 = new MyArrayList<int>(numbers);
                Console.WriteLine("4) Список из массива [1,2,3,4,5]:");
                list2.PrintList();

                Console.WriteLine($"5) list2.Contains(3): {list2.Contains(3)}");
                Console.WriteLine($"   list2.Contains(10): {list2.Contains(10)}");

                Console.WriteLine($"6) list2.Get(2): {list2.Get(2)}");
                list2.Set(2, 99);
                Console.WriteLine("   После list2.Set(2, 99):");
                list2.PrintList();

                Console.WriteLine($"7) list2.IndexOf(4): {list2.IndexOf(4)}");
                Console.WriteLine($"   list2.LastIndexOf(1): {list2.LastIndexOf(1)}");

                list2.Remove(99);
                Console.WriteLine("8) После list2.Remove(99):");
                list2.PrintList();

                var subList = list2.SubList(1, 4);
                Console.WriteLine("9) Подсписок list2.SubList(1, 4):");
                subList.PrintList();

                int[] newNumbers = { 100, 200 };
                list2.AddAll(newNumbers);
                Console.WriteLine("10) После list2.AddAll([100, 200]):");
                list2.PrintList();

                Console.WriteLine($"11) Размер: {list2.Size()}, Пустой: {list2.IsEmpty()}");

                int[] arrayFromList = list2.ToArray();
                Console.WriteLine($"12) ToArray(): [{string.Join(", ", arrayFromList)}]");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}