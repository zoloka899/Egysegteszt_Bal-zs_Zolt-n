using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using Egysegteszt_Balázs_Zoltán;


namespace Egysegteszt_Balázs_Zoltán
{ 

  
    namespace RectangleTests
    {
        [TestClass]
     
        public class RectangleAreaTests
        {
            
            [TestMethod]
            public void CalculateArea_PositiveNumbers_ReturnCorrectArea()
            {
                
                int result = Rectangle.CalculateArea(5, 10);
                Assert.AreEqual(50, result);
                
            }

            [TestMethod]
            public void CalculateArea_ZeroWidth_ReturnZero()
            {
                
                double result = RectangleAreaTests.CalculateArea(0, 10);
                Assert.AreEqual(0, result);
            }

            [TestMethod]
            public void CalculateArea_ZeroHeight_ReturnZero()
            {
                
                double result = RectangleAreaTests.CalculateArea(10, 0);
                Assert.AreEqual(0, result);
            }

            [TestMethod]
            [ExpectedException(typeof(ArgumentException))]
            public void CalculateArea_NegativeWidth_ThrowsException()
            {
                
                RectangleAreaTests.CalculateArea(-5, 10);
            }

            [TestMethod]
            [ExpectedException(typeof(ArgumentException))]
            public void CalculateArea_NegativeHeight_ThrowsException()
            {
              
                RectangleAreaTests.CalculateArea(10, -5);
            }

            [TestMethod]
            public void CalculateArea_LargeNumbers_ReturnsCorrectArea()
            {
                
                double result = RectangleAreaTests.CalculateArea(1000000, 2000000);
                Assert.AreEqual(2000000000000, result);
            }

            [TestMethod]
            public void CalculateArea_DecimalNumbers_ReturnsCorrectArea()
            {
                
                double result = RectangleAreaTests.CalculateArea(4.5, 8.2);
                Assert.AreEqual(36.9, result, 0.0001);
            }
        }
    }


}






