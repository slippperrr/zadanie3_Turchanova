using System;
using System.Collections.Generic;
using System.Linq;

namespace zd3_Library
{
    public class Department
    {
        public string Name { get; set; }
        public double BaseSalary { get; set; }
        public double Coefficient { get; set; }

        // Дополнительные поля
        public double Budget { get; set; }
        public string HeadName { get; set; }

        // Конструктор
        public Department(string name, double baseSalary, double coefficient,
                          double budget, string headName)
        {
            Name = name;
            BaseSalary = baseSalary;
            Coefficient = coefficient;
            Budget = budget;
            HeadName = headName;
        }

        // метод качества
        public virtual double GetQuality()
        {
            return BaseSalary * (100 + Coefficient);
        }

        // Вывод инфы
        public virtual string GetInfo()
        {
            return $"Отдел: {Name}, Оклад: {BaseSalary}, Коэф: {Coefficient}, " +
                   $"Бюджет: {Budget}, Руководитель: {HeadName}, Качество Q: {GetQuality():F2}";
        }


        // добавление по всем параметрам
        public static Department AddDepartment(string name, double baseSalary, double coefficient,
                                               double budget, string headName)
        {
            return new Department(name, baseSalary, coefficient, budget, headName);
        }

        // добавление по объекту 
        public static Department AddDepartment(Department existingDept)
        {
            return new Department(existingDept.Name, existingDept.BaseSalary, existingDept.Coefficient,
                                  existingDept.Budget, existingDept.HeadName);
        }

        // добавление с автоматическими значениями (только название)
        public static Department AddDepartment(string name)
        {
            // Значения по умолчанию
            return new Department(name, 30000, 10, 1000000, "Не назначен");
        }

        // удаление по имени
        public static bool RemoveDepartment(List<Department> departments, string name)
        {
            var dept = departments.FirstOrDefault(d => d.Name == name);
            if (dept != null)
            {
                return departments.Remove(dept);
            }
            return false;
        }

        // удаление по объекту
        public static bool RemoveDepartment(List<Department> departments, Department dept)
        {
            return departments.Remove(dept);
        }

        // удаление по индексу
        public static bool RemoveDepartment(List<Department> departments, int index)
        {
            if (index >= 0 && index < departments.Count)
            {
                departments.RemoveAt(index);
                return true;
            }
            return false;
        }
    }
}