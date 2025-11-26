using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using DemoExm;
namespace UnitTestProject1
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestMethod_OperatorQ()
        {
            var operator1 = new MobileOperator("МТС", 2.5, 1000);
            double result = operator1.Q();
            Assert.AreEqual(40000, result, 0.01);
        }
        [TestMethod]
        public void TestMethod_Null()
        {
            var operator1 = new MobileOperator("МТС", 0, 1000);
            double result = operator1.Q();
            Assert.AreEqual(0, result, 0.01);
        }
        [TestMethod]
        public void TestMethod_2znaka()
        {
            var operator1 = new MobileOperator("Теле2", 3.33, 333.33);
            double result = operator1.Q();
            double expected = 100 * 333.33 / 3.33;
            Assert.AreEqual(expected, result, 0.01);
        }
        [TestMethod]
        public void TestMethod_Bolshe()
        {
            var operator1 = new MobileOperator("Test", 1000, 1000000);
            double result = operator1.Q();
            Assert.AreEqual(100000, result, 0.01);
        }
        [TestMethod]
        public void TestMethod_Menshe()
        {
            var operator1 = new MobileOperator("Test", 0.01, 0.01);
            double result = operator1.Q();
            Assert.AreEqual(100, result, 0.01);
        }
    }
}
