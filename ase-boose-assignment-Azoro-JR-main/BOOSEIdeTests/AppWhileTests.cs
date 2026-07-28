using Microsoft.VisualStudio.TestTools.UnitTesting;
using BOOSE;
using BOOSEIde;

namespace BOOSEIdeTests
{
    [TestClass]
    public class AppWhileTests
    {
        [TestMethod]
        public void While_Loop_ShouldRepeatUntilConditionBecomesFalse()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            CommandFactory factory = new AppCommandFactory(canvas);
            AppStoredProgram program = new AppStoredProgram(canvas);
            IParser parser = new AppParser(factory, program);

            string code = @"int x = 0
                            while x < 3
                            x = x + 1
                            end while";

            // Act
            parser.ParseProgram(code);
            program.Run();

            // Assert
            Assert.AreEqual("3", program.GetVarValue("x"),
                "While loop did not execute until the condition became false.");
        }

        [TestMethod]
        public void While_Loop_WithFalseConditionInitially_ShouldNotExecuteBody()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            CommandFactory factory = new AppCommandFactory(canvas);
            AppStoredProgram program = new AppStoredProgram(canvas);
            IParser parser = new AppParser(factory, program);

            string code = @"int x = 5
                            while x < 3
                            x = x + 1
                            end while";

            // Act
            parser.ParseProgram(code);
            program.Run();

            // Assert
            Assert.AreEqual("5", program.GetVarValue("x"),
                "While loop body executed even though the condition was false initially.");
        }

        [TestMethod]
        public void While_Loop_ShouldUpdateVariableMultipleTimes()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            CommandFactory factory = new AppCommandFactory(canvas);
            AppStoredProgram program = new AppStoredProgram(canvas);
            IParser parser = new AppParser(factory, program);

            string code = @"int count = 1
                            while count < 5
                            count = count + 1
                            end while";

            // Act
            parser.ParseProgram(code);
            program.Run();

            // Assert
            Assert.AreEqual("5", program.GetVarValue("count"),
                "While loop did not update the variable to the expected final value.");
        }
    }
}