using Microsoft.VisualStudio.TestTools.UnitTesting;
using BOOSE;
using BOOSEIde;

namespace BOOSEIdeTests
{
    [TestClass]
    public class AppArrayTests
    {
        /// <summary>
        /// Helper subclass to expose protected members for testing.
        /// </summary>
        private class TestableAppArray : AppArray
        {
            public void SetProgram(StoredProgram program)
            {
                Program = program;
            }

            public void SetParameterText(string text)
            {
                parameterList = text;
            }

            public void CallCheckParameters()
            {
                CheckParameters(new string[0]);
            }

            public void CallProcessArrayParametersCompile(bool peekOrPoke)
            {
                ProcessArrayParametersCompile(peekOrPoke);
            }
        }

        [TestMethod]
        public void CheckParameters_WithThreeParameters_ShouldNotThrowException()
        {
            // Arrange
            TestableAppArray array = new TestableAppArray();
            array.SetParameterText("nums 5 int");

            // Act
            array.CallCheckParameters();

            // Assert
            Assert.IsTrue(true);
        }

        [TestMethod]
        public void CheckParameters_WithFourParameters_ShouldNotThrowException()
        {
            // Arrange
            TestableAppArray array = new TestableAppArray();
            array.SetParameterText("table 5 5 int");

            // Act
            array.CallCheckParameters();

            // Assert
            Assert.IsTrue(true);
        }

        [TestMethod]
        [ExpectedException(typeof(CommandException))]
        public void CheckParameters_WithTooFewParameters_ShouldThrowException()
        {
            // Arrange
            TestableAppArray array = new TestableAppArray();
            array.SetParameterText("nums 5");

            // Act
            array.CallCheckParameters();
        }

        [TestMethod]
        [ExpectedException(typeof(CommandException))]
        public void CheckParameters_WithTooManyParameters_ShouldThrowException()
        {
            // Arrange
            TestableAppArray array = new TestableAppArray();
            array.SetParameterText("table 5 5 int extra");

            // Act
            array.CallCheckParameters();
        }

        [TestMethod]
        [ExpectedException(typeof(CommandException))]
        public void ProcessArrayParametersCompile_Poke_WithMissingArray_ShouldThrowException()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            AppStoredProgram program = new AppStoredProgram(canvas);

            TestableAppArray array = new TestableAppArray();
            array.SetProgram(program);
            array.SetParameterText("x 0 = 10");

            // Act
            array.CallProcessArrayParametersCompile(true);
        }

        [TestMethod]
        [ExpectedException(typeof(CommandException))]
        public void ProcessArrayParametersCompile_Peek_WithMissingArray_ShouldThrowException()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            AppStoredProgram program = new AppStoredProgram(canvas);

            TestableAppArray array = new TestableAppArray();
            array.SetProgram(program);
            array.SetParameterText("y = x 0");

            // Act
            array.CallProcessArrayParametersCompile(false);
        }
    }
}