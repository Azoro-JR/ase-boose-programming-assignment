using Microsoft.VisualStudio.TestTools.UnitTesting;
using BOOSE;
using BOOSEIde;
using System;

namespace BOOSEIdeTests
{
    [TestClass]
    public class AppElseTests
    {
        [TestMethod]
        public void Else_WithFalseIfCondition_ShouldExecuteElseBlock()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            CommandFactory factory = new AppCommandFactory(canvas);
            AppStoredProgram program = new AppStoredProgram(canvas);
            IParser parser = new AppParser(factory, program);

            string code = @"int x = 5
if x == 0
x = 10
else
x = 20
end if";

            // Act
            parser.ParseProgram(code);
            program.Run();

            // Assert
            Assert.AreEqual("20", program.GetVarValue("x"),
                "Else block did not execute when the if condition was false.");
        }

        [TestMethod]
        public void Else_WithTrueIfCondition_ShouldBeSkipped()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            CommandFactory factory = new AppCommandFactory(canvas);
            AppStoredProgram program = new AppStoredProgram(canvas);
            IParser parser = new AppParser(factory, program);

            string code = @"int x = 0
if x == 0
x = 10
else
x = 20
end if";

            // Act
            parser.ParseProgram(code);
            program.Run();

            // Assert
            Assert.AreEqual("10", program.GetVarValue("x"),
                "Else block executed even though the if condition was true.");
        }

        [TestMethod]
        public void Else_WithoutMatchingIf_ShouldThrowParserException()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            CommandFactory factory = new AppCommandFactory(canvas);
            AppStoredProgram program = new AppStoredProgram(canvas);
            IParser parser = new AppParser(factory, program);

            string code = @"else
end if";

            // Act + Assert
            var ex = Assert.ThrowsException<ParserException>(() =>
            {
                parser.ParseProgram(code);
                program.Run();
            });

            Assert.IsTrue(
                ex.Message.Contains("No matching conditional command found"),
                "Expected parser error when else has no matching if.");
        }

        [TestMethod]
        public void Else_WithParameters_ShouldThrowException()
        {
            // Arrange
            AppElse elseCommand = new AppElse();

            // Act + Assert
            var ex = Assert.ThrowsException<CommandException>(() =>
            {
                elseCommand.CheckParameters(new string[] { "extra" });
            });

            Assert.AreEqual("Else does not take parameters", ex.Message);
        }

        [TestMethod]
        public void Else_WithoutParameters_ShouldNotThrowException()
        {
            // Arrange
            AppElse elseCommand = new AppElse();

            // Act
            elseCommand.CheckParameters(System.Array.Empty<string>());

            // Assert
            Assert.IsTrue(true);
        }
    }
}