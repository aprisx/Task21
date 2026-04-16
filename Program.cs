using System;
using System.Collections.Generic;

namespace MyHashMap21
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Задача 21. MyHashMap");
                Console.WriteLine("1 - Тестовая демонстрация всех методов");
                Console.WriteLine("2 - Интерактивное меню");
                Console.WriteLine("0 - Выход");
                Console.Write("Выберите пункт: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        RunDemo();
                        Pause();
                        break;
                    case "2":
                        RunInteractiveMenu();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Некорректный выбор.");
                        Pause();
                        break;
                }
            }
        }

        static void RunDemo()
        {
            Console.Clear();
            Console.WriteLine("Тестовая демонстрация всех методов");
            Console.WriteLine();

            MyHashMap<string, int> map = new MyHashMap<string, int>();

            Console.WriteLine("1. isEmpty()");
            Console.WriteLine(map.isEmpty());
            Console.WriteLine();

            Console.WriteLine("2. put()");
            Console.WriteLine($"put(\"apple\", 10) -> {FormatValue(map.put("apple", 10))}");
            Console.WriteLine($"put(\"banana\", 20) -> {FormatValue(map.put("banana", 20))}");
            Console.WriteLine($"put(\"orange\", 30) -> {FormatValue(map.put("orange", 30))}");
            Console.WriteLine($"put(\"banana\", 25) -> старое значение: {FormatValue(map.put("banana", 25))}");
            Console.WriteLine();

            Console.WriteLine("3. size()");
            Console.WriteLine(map.size());
            Console.WriteLine();

            Console.WriteLine("4. containsKey()");
            Console.WriteLine($"containsKey(\"apple\") -> {map.containsKey("apple")}");
            Console.WriteLine($"containsKey(\"pear\") -> {map.containsKey("pear")}");
            Console.WriteLine();

            Console.WriteLine("5. containsValue()");
            Console.WriteLine($"containsValue(25) -> {map.containsValue(25)}");
            Console.WriteLine($"containsValue(100) -> {map.containsValue(100)}");
            Console.WriteLine();

            Console.WriteLine("6. get()");
            Console.WriteLine($"get(\"banana\") -> {FormatValue(map.get("banana"))}");
            Console.WriteLine($"get(\"pear\") -> {FormatValue(map.get("pear"))}");
            Console.WriteLine();

            Console.WriteLine("7. keySet()");
            PrintCollection(map.keySet(), "Ключи");

            Console.WriteLine("8. entrySet()");
            List<MyHashMap<string, int>.Entry> entries = map.entrySet();
            Console.WriteLine("Пары ключ-значение:");
            foreach (var entry in entries)
            {
                Console.WriteLine(entry);
            }
            Console.WriteLine();

            Console.WriteLine("9. remove()");
            Console.WriteLine($"remove(\"apple\") -> {FormatValue(map.remove("apple"))}");
            Console.WriteLine($"remove(\"pear\") -> {FormatValue(map.remove("pear"))}");
            Console.WriteLine();

            Console.WriteLine("10. size() после удаления");
            Console.WriteLine(map.size());
            Console.WriteLine();

            Console.WriteLine("11. clear()");
            map.Clear();
            Console.WriteLine("Отображение очищено.");
            Console.WriteLine();

            Console.WriteLine("12. isEmpty() после clear()");
            Console.WriteLine(map.isEmpty());
            Console.WriteLine();
        }

        static void RunInteractiveMenu()
        {
            MyHashMap<string, string> map = new MyHashMap<string, string>();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Интерактивное меню MyHashMap");
                Console.WriteLine("1 - Добавить или обновить пару");
                Console.WriteLine("2 - Получить значение по ключу");
                Console.WriteLine("3 - Удалить по ключу");
                Console.WriteLine("4 - Проверить наличие ключа");
                Console.WriteLine("5 - Проверить наличие значения");
                Console.WriteLine("6 - Показать все ключи");
                Console.WriteLine("7 - Показать все пары");
                Console.WriteLine("8 - Размер");
                Console.WriteLine("9 - Проверить, пусто ли");
                Console.WriteLine("10 - Очистить");
                Console.WriteLine("0 - Назад");
                Console.Write("Выберите пункт: ");

                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.Write("Введите ключ: ");
                            string putKey = Console.ReadLine();
                            Console.Write("Введите значение: ");
                            string putValue = Console.ReadLine();
                            string oldValue = map.put(putKey, putValue);
                            Console.WriteLine($"Старое значение: {FormatValue(oldValue)}");
                            Pause();
                            break;

                        case "2":
                            Console.Write("Введите ключ: ");
                            string getKey = Console.ReadLine();
                            Console.WriteLine($"Значение: {FormatValue(map.get(getKey))}");
                            Pause();
                            break;

                        case "3":
                            Console.Write("Введите ключ: ");
                            string removeKey = Console.ReadLine();
                            Console.WriteLine($"Удалено значение: {FormatValue(map.remove(removeKey))}");
                            Pause();
                            break;

                        case "4":
                            Console.Write("Введите ключ: ");
                            string containsKey = Console.ReadLine();
                            Console.WriteLine(map.containsKey(containsKey));
                            Pause();
                            break;

                        case "5":
                            Console.Write("Введите значение: ");
                            string containsValue = Console.ReadLine();
                            Console.WriteLine(map.containsValue(containsValue));
                            Pause();
                            break;

                        case "6":
                            PrintCollection(map.keySet(), "Ключи");
                            Pause();
                            break;

                        case "7":
                            List<MyHashMap<string, string>.Entry> entries = map.entrySet();
                            if (entries.Count == 0)
                            {
                                Console.WriteLine("Отображение пустое.");
                            }
                            else
                            {
                                foreach (var entry in entries)
                                {
                                    Console.WriteLine(entry);
                                }
                            }
                            Pause();
                            break;

                        case "8":
                            Console.WriteLine($"Размер: {map.size()}");
                            Pause();
                            break;

                        case "9":
                            Console.WriteLine(map.isEmpty());
                            Pause();
                            break;

                        case "10":
                            map.Clear();
                            Console.WriteLine("Отображение очищено.");
                            Pause();
                            break;

                        case "0":
                            return;

                        default:
                            Console.WriteLine("Некорректный выбор.");
                            Pause();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"{ex.GetType().Name}: {ex.Message}");
                    Pause();
                }
            }
        }

        static string FormatValue<T>(T value)
        {
            return EqualityComparer<T>.Default.Equals(value, default) ? "null/default" : value.ToString();
        }

        static void PrintCollection<T>(IEnumerable<T> items, string title)
        {
            Console.WriteLine(title + ":");
            bool hasAny = false;

            foreach (T item in items)
            {
                Console.WriteLine(item);
                hasAny = true;
            }

            if (!hasAny)
            {
                Console.WriteLine("Пусто");
            }

            Console.WriteLine();
        }

        static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Нажмите Enter для продолжения...");
            Console.ReadLine();
        }
    }
}