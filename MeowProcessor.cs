
namespace Lab
{
    /// <summary>
    /// Класс, ВЫЗОВ МЕТОДА У ВСЕХ ОБЪЕКТОВ.
    /// </summary>
    public static class MeowProcessor
    {
        /// <summary>
        /// ВЫЗОВ У КАЖДОГО ОБЪЕКТА ЦИКЛ
        /// </summary>
        public static void MakeAllMeow(IMeowable[] arr)
        {
            if (arr == null) return;

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] != null)
                    arr[i].Meow();
            }
        }
    }
}
