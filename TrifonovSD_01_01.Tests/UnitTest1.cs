using Microsoft.VisualStudio.TestTools.UnitTesting;

using TrifonovSD_01_01;
using System;

namespace TrifonovSD_01_01.Tests
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestMethod1()
        {
            Food food = new Food("Овсянка", 12.0, 62.0);
            double expected = 556.0;
            Assert.AreEqual(expected, food.GetQuality(), 0.01);
        }
        [TestMethod]
        public void TestMethod2()
        {
            FoodWithZhir foodWithZhir = new FoodWithZhir("Молоко", 3.0, 4.7, 3.2);
            double expected = 91.92;
            Assert.AreEqual(expected, foodWithZhir.GetQuality(), 0.01);
        }

        [TestMethod]
        public void TestMethod3()
        {
            FoodWithZhir foodWithZhir = new FoodWithZhir("Масло", 0.8, 1.3, 82.5);
            double expected = -803.40;
            Assert.AreEqual(expected, foodWithZhir.GetQuality(), 0.01);
        }
    }
}