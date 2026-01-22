using System;

namespace Lab
{
    /// <summary>
    /// Класс Кота используем интерфейс
    /// </summary>
    public class Cat : IMeowable
    {
        /// <summary>
        /// Имя
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// ОБЪЕКТ КОТ С ИМЕНЕМ
        /// </summary>
        public Cat(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя не может быть пустым.");

            Name = name;
        }

        /// <summary>
        /// МЯУ ОДИН РАЗ
        /// </summary>
        public void Meow()
        {
            Console.WriteLine($"{Name}: мяу!");
        }

        /// <summary>
        /// МЯУ N
        /// </summary>
        public void Meow(int n)
        {
            if (n <= 0) return;

            Console.Write($"{Name}: ");
            for (int i = 0; i < n; i++)
            {
                Console.Write(i == n - 1 ? "МЯУ!" : "мяу-");
            }
            Console.WriteLine();
        }

        public override string ToString() => $"кот: {Name}";
    }
}
