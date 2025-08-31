using System;

namespace CalculatorBMI
{
    /// <summary>
    /// Класс для расчёта ИМТ и определения категории.
    /// </summary>
    public class BMICalculator
    {
        /// <summary>
        /// Вычисляет индекс массы тела ИМТ.
        /// </summary>
        /// <param name="weight">Вес в килограммах. Должен быть больше 0.</param>
        /// <param name="height">Рост в метрах. Должен быть больше 0.</param>
        /// <returns>Значение ИМТ с плавающей точкой.</returns>
        /// <exception cref="ArgumentException">
        /// Вызывается, если <paramref name="weight"/> или <paramref name="height"/> меньше или равны нулю.
        /// </exception>
        public double CalculateBMI(double weight, double height)
        {
            if (height <= 0)
                throw new ArgumentException("Рост должен быть больше 0");

            if (weight <= 0)
                throw new ArgumentException("Вес должен быть больше 0");

            return weight / (height * height);
        }
        /// <summary>
        /// Определяет категорию ИМТ на основе его значения.
        /// </summary>
        /// <param name="bmi">Значение ИМТ.</param>
        /// <returns>
        /// Описывает категорию ИМТ 
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Вызывается, если значение <paramref name="bmi"/> меньше или равно 0 или больше 100.
        /// </exception>
        public string GetCategoryBMI(double bmi)
        {
            if (bmi <= 0 || bmi > 100)
                throw new ArgumentException("Нереалистичные значения");

            if (bmi < 18.5)
                return "- Ниже нормального";
            else if (bmi < 25)
                return "- Нормальный";
            else
                return "- Выше нормального";
        }
    }
}
