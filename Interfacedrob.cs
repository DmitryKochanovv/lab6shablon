namespace Lab
{
    /// <summary>
    /// Интерфейс дробь:
    /// получение вещественного значения и установка числителя/знаменателя.
    /// </summary>
    public interface IFractionExtended
    {
        /// <summary>
        /// ЧИСЛИТЕЛЬ ДРОБИ
        /// </summary>
        void SetNumerator(int n);

        /// <summary>
        /// ЗНАМЕНАТЕЛЬ ДРОБИ
        /// </summary>
        void SetDenominator(int d);

        /// <summary>
        /// ПОЛУЧИТЬ ЗНАЧЕНИЕ ДРОБИ.
        /// </summary>
        double GetValue();
    }
}
