using System;

namespace Lab
{
    class Program
    {

        /// <summary>
        /// МЕЙН МЕТОД ВЫПОЛНЕНИЕ ВСЕХ ЗАДАЧ
        /// </summary>
        static void Main()
        {
            

            Console.WriteLine("=== ЗАДАНИЕ 1.1: Кот мяукает ===");
            Cat barsik = new Cat("Барсик");
            barsik.Meow();      
            barsik.Meow(3);     

            Console.WriteLine("\n=== ЗАДАНИЕ 1.2: Интерфейс мяуканья ===");

            IMeowable[] meowers =
            {
                new Cat("Мурзик"),
                new Cat("Том"),
                new Cat("Леопольд")
            };

            MeowProcessor.MakeAllMeow(meowers);

            Console.WriteLine("\n=== ЗАДАНИЕ 1.3: Количество мяуканий (шаблон-обёртка) ===");

            Cat originalCat = new Cat("Рыжик");
            CatMeowCounter countedCat = new CatMeowCounter(originalCat);

            ///<summary>
            ///Передаём обёрнутого кота в метод, который ничего не знает про счётчик
            ///</summary>>
            IMeowable[] arr2 = { countedCat, countedCat, countedCat };
            MeowProcessor.MakeAllMeow(arr2);

            Console.WriteLine($"Рыжик мяукал: {countedCat.GetMeowCount()} раз");

            

            Console.WriteLine("\n=== ЗАДАНИЕ 2.1: Операции с дробями ===");

            Fraction f1 = new Fraction(1, 3);
            Fraction f2 = new Fraction(2, 3);
            Fraction f3 = new Fraction(3, 4);

            Console.WriteLine($"{f1} + {f2} = {f1 + f2}");
            Console.WriteLine($"{f1} - {f2} = {f1 - f2}");
            Console.WriteLine($"{f1} * {f2} = {f1 * f2}");
            Console.WriteLine($"{f1} / {f2} = {f1 / f2}");

            Console.WriteLine("\nПример сложного выражения:");
            Fraction result = ((f1 + f2) / f3) - 5;
            Console.WriteLine($"f1.sum(f2).div(f3).minus(5) = {result}");

            Console.WriteLine("\n=== ЗАДАНИЕ 2.2: Сравнение дробей ===");
            Fraction f4 = new Fraction(1, 3);
            Console.WriteLine($"{f1} == {f4}? {f1.Equals(f4)}");

            Console.WriteLine("\n=== ЗАДАНИЕ 2.3: Клонирование дроби ===");
            Fraction clone = (Fraction)f1.Clone();
            Console.WriteLine($"Оригинал: {f1}, клон: {clone}");

            Console.WriteLine("\n=== ЗАДАНИЕ 2.4: Шаблон-обёртка для кэширования дроби ===");

            Fraction baseFraction = new Fraction(1, 2);
            FractionCached cached = new FractionCached(baseFraction);

            Console.WriteLine($"Дробь: {cached}");
            Console.WriteLine("Первый вызов GetValue(): " + cached.GetValue());
            Console.WriteLine("Второй вызов GetValue(): " + cached.GetValue());

            cached.SetNumerator(3);
            Console.WriteLine("\nПосле изменения числителя:");
            Console.WriteLine($"Дробь: {cached}");
            Console.WriteLine("Новый GetValue(): " + cached.GetValue());

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
