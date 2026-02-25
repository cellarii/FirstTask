using Microsoft.VisualStudio.TestTools.UnitTesting;
using FirstTask;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstTask.Tests
{
    [TestClass()]
    public class LogicTests
    {
        [TestMethod()]
        public void NumbersAreEqual()
        {
            var a = 7;
            var b = 7;
            var c = 7;

            var result = Logic.Compare(a, b, c);

            Assert.AreEqual(null, result);
        }

        [TestMethod()]
        public void NotAllNumbersAreDifferent1()
        {
            var a = 7;
            var b = 7;
            var c = 11;

            var result=Logic.Compare(a, b, c);

            Assert.AreEqual(null, result);
        }

        [TestMethod()]
        public void NotAllNumbersAreDifferent2()
        {
            var a = 7;
            var b = 11;
            var c = 7;

            var result = Logic.Compare(a, b, c);

            Assert.AreEqual(null, result);
        }

        [TestMethod()]
        public void NotAllNumbersAreDifferent3()
        {
            var a = 11;
            var b = 7;
            var c = 7;

            var result = Logic.Compare(a, b, c);

            Assert.AreEqual(null, result);
        }

        [TestMethod()]
        public void AllNumbersAreDifferent()
        {
            var a = 7;
            var b = 11;
            var c = 49;

            var result=Logic.Compare(a, b, c);

            Assert.AreEqual(49, result.Max);
            Assert.AreEqual(7, result.Min);
            Assert.AreEqual(11, result.Avg);
        }

        [TestMethod()]
        public void NegativeNumbers()
        {
            var a = -10;
            var b = -1;
            var c = -3;
            
            var result = Logic.Compare(a, b, c);

            Assert.AreEqual(-1, result.Max);
            Assert.AreEqual(-10, result.Min);
            Assert.AreEqual(-3, result.Avg);
        }

        [TestMethod()]
        public void ZeroAmongNumbers()
        {
            var a = 10;
            var b = -10;
            var c = 1;
            
            var result = Logic.Compare(a, b, c);
            Assert.AreEqual(10, result.Max);
            Assert.AreEqual(-10, result.Min);
            Assert.AreEqual(1, result.Avg);
        }
    }
}