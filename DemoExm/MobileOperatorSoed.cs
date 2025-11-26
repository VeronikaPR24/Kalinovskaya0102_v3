using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoExm
{
    public class MobileOperatorSoed : MobileOperator//класс наследник, оператор с доп оплатой 
    {
        public bool Soed;

        public MobileOperatorSoed(string name, double cost, double area, bool soed): base(name, cost, area)//конструктор класса
        {
            Soed = soed;
        }

        public override double Q()//расчет оплаты с учетом оплаты
        {
            double baseQ = base.Q();
            return Soed ? 0.5 * baseQ : 2.5 * baseQ;
        }

        public override string GetInfo()//вывод информации
        {
            return base.GetInfo() + $"\nПлата за соединение: {(Soed ? "Да" : "Нет")}\nQp: {Q():F2}";
        }
    }
}
