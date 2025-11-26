using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoExm
{
    public class MobileOperator //базовый класс
    {
        public string Name;
        public double Cost;
        public double Area;

        public MobileOperator(string name, double cost, double area)//конструктор класса
        {
            Name = name;
            Cost = cost;
            Area = area;
        }

        public virtual double Q()//расчет кол-ва связи по формуле 
        {
            if (Cost == 0) return 0;
            return 100 * Area / Cost;
        }

        public virtual string GetInfo()//вывод информации 
        {
            return $"{Name}\nСтоимость: {Cost} руб/мин\nПлощадь: {Area}\nQ: {Q():F2}";
        }
    }
}
