using System;

namespace Lab
{
    /// <summary>
    /// ОБЁРТКА кэширующая вещественное значение.
    ///Fraction не изменяя её.
    /// </summary>
    public class FractionCached : IFractionExtended
    {
        private readonly Fraction fraction;
        private double? cachedValue = null;

        /// <summary>
        /// ОБЁРТКА ДРОБИ
        /// </summary>
        public FractionCached(Fraction fraction)
        {
            this.fraction = fraction ?? throw new ArgumentNullException(nameof(fraction));
        }

        /// <summary>
        /// Устанавливает числитель и сброс кэша.
        /// </summary>
        public void SetNumerator(int n)
        {
            fraction.Numerator = n;
            cachedValue = null;
        }

        /// <summary>
        /// Устанавливает знаменатель и сбрасывает кэша.
        /// </summary>
        public void SetDenominator(int d)
        {
            fraction.Denominator = d;
            cachedValue = null;
        }

        /// <summary>
        /// Возвращает вещественное значение дроби кэширование.
        /// </summary>
        public double GetValue()
        {
            if (cachedValue == null)
                cachedValue = (double)fraction.Numerator / fraction.Denominator;

            return cachedValue.Value;
        }

        public override string ToString() => fraction.ToString();
    }
}
