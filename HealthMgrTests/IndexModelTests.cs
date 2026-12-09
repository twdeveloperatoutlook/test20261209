using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WebBMI.Pages;

namespace HealthMgr.Tests
{
    [TestClass]
    public class IndexModelTests
    {
        [TestMethod]
        public void OnGetDoesNotShowHealthAdvice()
        {
            var model = new IndexModel(NullLogger<IndexModel>.Instance);

            model.OnGet();

            Assert.AreEqual(string.Empty, model.HealthAdvice);
        }

        [DataTestMethod]
        [DataRow(50, "體重過輕")]
        [DataRow(60, "健康體重")]
        [DataRow(70, "體重過重")]
        [DataRow(80, "肥胖")]
        public void OnPostCalculateShowsHealthAdvice(int weight, string category)
        {
            var model = new IndexModel(NullLogger<IndexModel>.Instance)
            {
                fieldHeight = 170,
                fieldWeight = weight
            };

            model.OnPostCalculate();

            Assert.AreEqual(weight / (1.7f * 1.7f), model.BmiResult);
            StringAssert.StartsWith(model.HealthAdvice, category);
        }

        [DataTestMethod]
        [DataRow(0, 70)]
        [DataRow(-170, 70)]
        [DataRow(170, 0)]
        [DataRow(170, -70)]
        public void OnPostCalculateRejectsInvalidMeasurements(int height, int weight)
        {
            var model = new IndexModel(NullLogger<IndexModel>.Instance)
            {
                fieldHeight = height,
                fieldWeight = weight
            };

            model.OnPostCalculate();

            Assert.IsFalse(model.ModelState.IsValid);
            Assert.AreEqual(0f, model.BmiResult);
            Assert.AreEqual(string.Empty, model.HealthAdvice);
        }

        [TestMethod]
        public void OnPostCalculateRejectsBindingErrors()
        {
            var model = new IndexModel(NullLogger<IndexModel>.Instance)
            {
                fieldHeight = 170,
                fieldWeight = 70
            };
            model.ModelState.AddModelError("fieldHeight", "Invalid value");

            model.OnPostCalculate();

            Assert.AreEqual(0f, model.BmiResult);
            Assert.AreEqual(string.Empty, model.HealthAdvice);
        }
    }
}
