using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using zd3_Library;

namespace zd3_TestProject
{
    public class DepartmentTests
    {
        // Тесты бызового класса

        [Fact]
        public void Test_Kachestvo()
        {
            // Arrange
            var dept = new Department("Test", 1000, 20, 2000000, "Иванов И.И.");

            // Act
            double quality = dept.GetQuality();

            // Assert
            Assert.Equal(120000, quality);
        }

        [Fact]
        public void Test_Kachestvo_NolKoef()
        {
            var dept = new Department("Test", 1000, 0, 2000000, "Иванов И.И.");
            double quality = dept.GetQuality();
            Assert.Equal(100000, quality);
        }

        [Fact]
        public void Test_Dobavlenie1_VseParametry()
        {
            var dept = Department.AddDepartment("NewDept", 2000, 15, 1500000, "Петров П.П.");

            Assert.NotNull(dept);
            Assert.Equal("NewDept", dept.Name);
            Assert.Equal(2000, dept.BaseSalary);
            Assert.Equal(15, dept.Coefficient);
            Assert.Equal(1500000, dept.Budget);
            Assert.Equal("Петров П.П.", dept.HeadName);
        }

        [Fact]
        public void Test_Dobavlenie2_Kopirovanie()
        {
            var original = new Department("Original", 3000, 25, 2000000, "Сидоров С.С.");
            var copy = Department.AddDepartment(original);

            Assert.NotNull(copy);
            Assert.Equal(original.Name, copy.Name);
            Assert.Equal(original.BaseSalary, copy.BaseSalary);
            Assert.NotSame(original, copy);
        }

        [Fact]
        public void Test_Dobavlenie3_TolkoNazvanie()
        {
            var dept = Department.AddDepartment("AutoDept");

            Assert.NotNull(dept);
            Assert.Equal("AutoDept", dept.Name);
            Assert.Equal(30000, dept.BaseSalary);
            Assert.Equal(10, dept.Coefficient);
            Assert.Equal(1000000, dept.Budget);
            Assert.Equal("Не назначен", dept.HeadName);
        }

        [Fact]
        public void Test_Delete1_PoImeni()
        {
            var departments = new List<Department>
            {
                new Department("Dept1", 1000, 10, 1000000, "Head1"),
                new Department("Dept2", 2000, 20, 2000000, "Head2")
            };

            bool result = Department.RemoveDepartment(departments, "Dept1");

            Assert.True(result);
            Assert.Single(departments);
            Assert.Equal("Dept2", departments[0].Name);
        }

        [Fact]
        public void Test_Delete2_PoObektu()
        {
            var deptToRemove = new Department("ToRemove", 1000, 10, 1000000, "Head");
            var departments = new List<Department>
            {
                deptToRemove,
                new Department("Keep", 2000, 20, 2000000, "Head2")
            };

            bool result = Department.RemoveDepartment(departments, deptToRemove);

            Assert.True(result);
            Assert.Single(departments);
            Assert.Equal("Keep", departments[0].Name);
        }

        [Fact]
        public void Test_Delete3_PoIndexu()
        {
            var departments = new List<Department>
            {
                new Department("Dept1", 1000, 10, 1000000, "Head1"),
                new Department("Dept2", 2000, 20, 2000000, "Head2"),
                new Department("Dept3", 3000, 30, 3000000, "Head3")
            };

            bool result = Department.RemoveDepartment(departments, 1);

            Assert.True(result);
            Assert.Equal(2, departments.Count);
            Assert.Equal("Dept1", departments[0].Name);
            Assert.Equal("Dept3", departments[1].Name);
        }

        [Fact]
        public void Test_Delete_NeNayden()
        {
            var departments = new List<Department>
            {
                new Department("Dept1", 1000, 10, 1000000, "Head1")
            };

            bool result = Department.RemoveDepartment(departments, "NonExistent");

            Assert.False(result);
            Assert.Single(departments);
        }

        [Fact]
        public void Test_Info_NePusto()
        {
            var dept = new Department("Test", 1000, 20, 2000000, "Иванов И.И.");
            string info = dept.GetInfo();

            Assert.NotEmpty(info);
            Assert.Contains("Test", info);
            Assert.Contains("1000", info);
        }

        // Тесты вредного отдела

        [Fact]
        public void Test_Vredny_Kachestvo()
        {
            var dept = new HazardousDepartment("Hazard", 1000, 20, 2000000, "Head", 2, true, "Средний");
            double quality = dept.GetQuality();
            Assert.Equal(180000, quality);
        }

        [Fact]
        public void Test_Vredny_Kachestvo_Vrednost1()
        {
            var dept = new HazardousDepartment("Hazard", 1000, 20, 2000000, "Head", 1, true, "Средний");
            double quality = dept.GetQuality();
            Assert.Equal(240000, quality);
        }

        [Fact]
        public void Test_Vredny_Kachestvo_Vrednost3()
        {
            var dept = new HazardousDepartment("Hazard", 1000, 20, 2000000, "Head", 3, true, "Средний");
            double quality = dept.GetQuality();
            Assert.Equal(160000, quality);
        }

        [Fact]
        public void Test_Vredny_Vrednost0()
        {
            var dept = new HazardousDepartment("Hazard", 1000, 20, 2000000, "Head", 0, true, "Средний");
            double quality = dept.GetQuality();
            Assert.Equal(120000, quality);
        }

        [Fact]
        public void Test_Vredny_Oshibka_Minus()
        {
            Assert.Throws<ArgumentException>(() =>
                new HazardousDepartment("Bad", 1000, 20, 2000000, "Head", -1, true, "Class"));
        }

        [Fact]
        public void Test_Vredny_Oshibka_Bolshe3()
        {
            Assert.Throws<ArgumentException>(() =>
                new HazardousDepartment("Bad", 1000, 20, 2000000, "Head", 4, true, "Class"));
        }

        [Fact]
        public void Test_Vredny_Info()
        {
            var dept = new HazardousDepartment("Hazard", 1000, 20, 2000000, "Head", 2.5, true, "Высокий");
            string info = dept.GetInfo();

            Assert.Contains("Вредность:", info);
            Assert.Contains("Спецзащита: Да", info);
            Assert.Contains("Высокий", info);
        }

        [Fact]
        public void Test_Vredny_NetZaschity()
        {
            var dept = new HazardousDepartment("Hazard", 1000, 20, 2000000, "Head", 1.5, false, "Низкий");
            string info = dept.GetInfo();
            Assert.Contains("Спецзащита: Нет", info);
        }

        
        // Тесты границ

        [Fact]
        public void Test_Kachestvo_NolOklad()
        {
            var dept = new Department("Zero", 0, 20, 2000000, "Head");
            double quality = dept.GetQuality();
            Assert.Equal(0, quality);
        }

        [Fact]
        public void Test_Kachestvo_OtrKoef()
        {
            var dept = new Department("Negative", 1000, -10, 2000000, "Head");
            double quality = dept.GetQuality();
            Assert.Equal(90000, quality);
        }
    }
}