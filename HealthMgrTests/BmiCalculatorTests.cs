using Microsoft.VisualStudio.TestTools.UnitTesting;
using HealthMgr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthMgr.Tests
{
    [TestClass()]
    public class BmiCalculatorTests
    {
        [TestMethod()]
        public void CalculateTest()
        {
            HealthMgr.BmiCalculator bmi = new HealthMgr.BmiCalculator();
            bmi.Height = 170;
            bmi.Weight = 70;

            var result = bmi.Calculate();

            Assert.AreEqual("24.22", result.ToString("00.00"));
        }

        [DataTestMethod]
        [DataRow(18.49f, "體重過輕：建議均衡飲食，攝取足夠營養，並諮詢醫師或營養師。")]
        [DataRow(18.5f, "健康體重：建議維持均衡飲食與規律運動。")]
        [DataRow(23.99f, "健康體重：建議維持均衡飲食與規律運動。")]
        [DataRow(24f, "體重過重：建議調整飲食，增加規律運動，逐步管理體重。")]
        [DataRow(26.99f, "體重過重：建議調整飲食，增加規律運動，逐步管理體重。")]
        [DataRow(27f, "肥胖：建議諮詢醫師或營養師，制定合適的飲食與運動計畫。")]
        [DataRow(40f, "肥胖：建議諮詢醫師或營養師，制定合適的飲食與運動計畫。")]
        [DataRow(0f, "")]
        [DataRow(-1f, "")]
        [DataRow(float.NaN, "")]
        [DataRow(float.PositiveInfinity, "")]
        [DataRow(float.NegativeInfinity, "")]
        public void GetHealthAdviceTest(float bmi, string expected)
        {
            Assert.AreEqual(expected, BmiCalculator.GetHealthAdvice(bmi));
        }
    }
}