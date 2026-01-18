using System;

namespace _15_Homeworke
{
    static class ExtensionMethods
    {
        // ===== Завдання 1 =====
        public static bool IsPalindrome(this string text)
        {
            if (string.IsNullOrEmpty(text))
                throw new Exception("Рядок порожній або null");

            text = text.ToLower().Replace(" ", "");

            for (int i = 0; i < text.Length / 2; i++)
            {
                if (text[i] != text[text.Length - i - 1])
                    return false;
            }
            return true;
        }

        // ===== Завдання 2=====
        public static string Encrypt(this string text, int key)
        {
            if (string.IsNullOrEmpty(text))
                throw new Exception("Неможливо зашифрувати порожній рядок");

            string result = "";

            foreach (char c in text)
            {
                result += (char)(c + key);
            }
            return result;
        }

        // ===== Завдання 3 =====
        public static int CountSameElements(this Array arr)
        {
            if (arr == null || arr.Length == 0)
                throw new Exception("Масив порожній або null");

            int count = 0;

            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr.GetValue(i).Equals(arr.GetValue(j)))
                        count++;
                }
            }
            return count;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Завдання 1
                string word = "шалаш";
                Console.WriteLine($"Паліндром: {word.IsPalindrome()}");

                // Завдання 2
                string text = "Привіт";
                Console.WriteLine($"Зашифровано: {text.Encrypt(3)}");

                // Завдання 3
                int[] numbers = { 1, 2, 3, 2, 4, 1, 1 };
                Console.WriteLine($"Однакових елементів: {numbers.CountSameElements()}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Помилка: " + ex.Message);
            }
        }
    }
}