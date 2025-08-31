using System;

namespace CalculatorBMI
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Console.Title = "Калькулятор ИМТ";
            
            BMICalculator bodyMassIndexCalculator = new BMICalculator();

            while (true)
            {
                //Вводим вес из консоли и проверяем значения
                Console.Write("Введите вес в килограммах в формате 'n,nn': ");
                string inputWeight = Console.ReadLine();
                double weight;
                bool isValidWeight = double.TryParse(inputWeight, out weight);

                if (!isValidWeight || weight <= 0)
                {
                    Console.WriteLine("Ошибка ввода веса");
                    continue;
                }

                //Вводим рост из консоли и проверяем значения
                Console.Write("Введите рост в метрах в формате 'n,nn': ");
                string inputHeight = Console.ReadLine();
                double height;
                bool isValidHeight = double.TryParse(inputHeight, out height);

                if (!isValidHeight || height <= 0)
                {
                    Console.WriteLine("Ошибка ввода роста");
                    continue;
                }

                //Вызываем методы для расчета и выводим результат
                try
                {
                    double bmiResult = bodyMassIndexCalculator.CalculateBMI(weight, height);
                    string categoryBMI = bodyMassIndexCalculator.GetCategoryBMI(bmiResult);

                    Console.WriteLine($"ИМТ = {bmiResult:F1} {categoryBMI}");
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }                
            }
            Console.ReadKey();
        }
    }
}
