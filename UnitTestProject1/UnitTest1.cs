using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestProject1
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestMethod1()
        {
            Assert.AreEqual(5, 3+ 2);
            //Assert.AreEqual(5, 2 + 3);
            Assert.AreEqual(4, 2 * 2);
            Assert.AreEqual(2, 6 / 3);
            Assert.AreEqual(1, 7 % 3);
        }
    }
}
