using System;

namespace zd3_Library
{
    public class HazardousDepartment : Department
    {
        private double harmfulness;

        public double Harmfulness
        {
            get => harmfulness;
            set
            {
                if (value < 0 || value > 3)
                    throw new ArgumentException("Вредность должна быть от 0 до 3");
                harmfulness = value;
            }
        }

        public bool HasSpecialProtection { get; set; }
        public string HazardClass { get; set; }

        // Конструктор
        public HazardousDepartment(string name, double baseSalary, double coefficient,
                                   double budget, string headName,
                                   double harmfulness, bool hasSpecialProtection, string hazardClass)
            : base(name, baseSalary, coefficient, budget, headName)
        {
            Harmfulness = harmfulness;
            HasSpecialProtection = hasSpecialProtection;
            HazardClass = hazardClass;
        }

        // переопр метод
        public override double GetQuality()
        {
            double baseQuality = base.GetQuality();
            if (Harmfulness == 0)
                return baseQuality;
            return baseQuality + baseQuality / Harmfulness;
        }

        // Переопределенный вывод инфы
        public override string GetInfo()
        {
            return $"{base.GetInfo()}, Вредность: {Harmfulness}, Спецзащита: {(HasSpecialProtection ? "Да" : "Нет")}, " +
                   $"Класс: {HazardClass}, Качество Qp: {GetQuality():F2}";
        }
    }
}