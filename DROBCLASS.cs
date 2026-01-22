using System;

namespace Lab
{
    /// <summary>
    /// Класс ДРОБЬ
    /// </summary>
    public class Fraction : ICloneable
    {
        private int numerator;
        private int denominator;

        /// <summary>
        /// ЧислителЬ
        /// </summary>
        public int Numerator
        {
            get => numerator;
            set => numerator = value;
        }

        /// <summary>
        /// Знаменатель дроби не может быть 0
        /// </summary>
        public int Denominator
        {
            get => denominator;
            set
            {
                if (value == 0)
                    throw new ArgumentException("Знаменатель не может быть 0.");

                if (value < 0)
                {
                    numerator = -numerator;
                    denominator = -value;
                }
                else
                {
                    denominator = value;
                }
            }
        }

        /// <summary>
        /// СОЗДАЁМ ОБЪЕКТ ДРОБЬ
        /// </summary>
        public Fraction(int num, int den)
        {
            Numerator = num;
            Denominator = den;
        }

        /// <summary>
        /// Строковое представление вида "числитель/знаменатель".
        /// </summary>
        public override string ToString() => $"{numerator}/{denominator}";

        /// <summary>
        /// ОПЕРАЦИИ ДРОБИ
        /// A/B + C/D общий знаменатель для 2 вариаций дробь +5 5+ дробь
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        public static Fraction operator +(Fraction a, Fraction b)
        {
            return new Fraction(
                a.numerator * b.denominator + b.numerator * a.denominator,
                a.denominator * b.denominator);
        }

        public static Fraction operator +(Fraction a, int b)
        {
            return new Fraction(
                a.numerator + b * a.denominator,
                a.denominator);
        }

        /// <summary>
        /// ВЫЧИТАНИЕ
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        public static Fraction operator -(Fraction a, Fraction b)
        {
            return new Fraction(
                a.numerator * b.denominator - b.numerator * a.denominator,
                a.denominator * b.denominator);
        }

        public static Fraction operator -(Fraction a, int b)
        {
            return new Fraction(
                a.numerator - b * a.denominator,
                a.denominator);
        }


        /// <summary>
        /// УМНОЖЕНИЕ
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        public static Fraction operator *(Fraction a, Fraction b)
        {
            return new Fraction(
                a.numerator * b.numerator,
                a.denominator * b.denominator);
        }

        public static Fraction operator *(Fraction a, int b)
        {
            return new Fraction(
                a.numerator * b,
                a.denominator);
        }


        /// <summary>
        /// ДЕЛЕНИЕ
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        public static Fraction operator /(Fraction a, Fraction b)
        {
            return new Fraction(
                a.numerator * b.denominator,
                a.denominator * b.numerator);
        }

        public static Fraction operator /(Fraction a, int b)
        {
            return new Fraction(
                a.numerator,
                a.denominator * b);
        }

        /// <summary>
        /// ЧИСЛИТЕЛЬ И ЗНАМЕНАТЕЛЬ ДРОБИ РАВНЫ 1/2 1/2
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>

        public override bool Equals(object obj)
        {
            Fraction f = obj as Fraction;
            if (f == null) return false;
            return numerator == f.numerator && denominator == f.denominator;
        }

        public override int GetHashCode() => numerator ^ denominator;

        /// <summary>
        /// КЛОНИРОВАНИЕ
        /// </summary>
        /// <returns></returns>

        public object Clone() => new Fraction(numerator, denominator);
    }
}
