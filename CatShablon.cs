using System;

namespace Lab
{
    /// <summary>
    /// ШАБЛОН КОТА, СЧЁТ количество мяуканий.
    /// Шаблон не изменяем Cat.
    /// </summary>
    public class CatMeowCounter : IMeowable
    {
        private readonly Cat cat;
        private int meowCount = 0;

        /// <summary>
        /// СОЗДАЁМ ОБЁРТКУ ОБЪЕКТА КОТ
        /// </summary>
        public CatMeowCounter(Cat cat)
        {
            this.cat = cat ?? throw new ArgumentNullException(nameof(cat));
        }

        /// <summary>
        /// ВЫЗОВ МЕТОДА МЯУ И СЧЁТЧИК +1
        /// </summary>
        public void Meow()
        {
            cat.Meow();
            meowCount++;
        }

        /// <summary>
        /// ВЫЗОВ МЯУ N РАЗ И СЧЁТЧИК +N
        /// </summary>
        public void Meow(int n)
        {
            if (n <= 0) return;

            cat.Meow(n);
            meowCount += n;
        }

        /// <summary>
        /// ВЫВОД СЧЁТЧИКА
        /// </summary>
        public int GetMeowCount() => meowCount;

        public override string ToString() => cat.ToString();
    }
}
