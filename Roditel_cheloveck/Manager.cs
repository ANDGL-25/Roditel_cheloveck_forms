using System;
using System.Collections.Generic;
using System.Text;

namespace roditel_rabochie
{
    internal class Manager: Employee
    {
        protected double HourlyRate; 

        public double hourlyRate
        {
            get => HourlyRate;
            set => HourlyRate = value;
        }

        public int WorkHours
        {
            get => WorkHours;
            set => WorkHours = value;
        }

       
        public Manager() : base()
        {
            HourlyRate = 0;
            WorkHours = 0;
            this.HourlyRate = 0;
            Console.WriteLine("Конструктор Manager без параметров");
        }

        
        public Manager(string fio, DateTime data, double HourlyRate, DateTime EmploymentDate)
            : base(fio, data, 0, EmploymentDate)
        {
            this.HourlyRate = HourlyRate;
            Console.WriteLine("Конструктор Manager с параметрами");
        }

        // Метод для расчета зарплаты по отработанным часам

        public override double GetSalary()
        {
            return SetWorkHours(160);
        }

        
        public double GetSalary(int hours)
        {
            return SetWorkHours(hours);
        }

        public double SetWorkHours(int hours)
        {
            return HourlyRate * hours;
        }
        public override string ToString()
        {
            return base.ToString().Replace("Сотрудник", "Менеджер") + $", Стоимость часа: {HourlyRate} руб.";
        }
    }
}
