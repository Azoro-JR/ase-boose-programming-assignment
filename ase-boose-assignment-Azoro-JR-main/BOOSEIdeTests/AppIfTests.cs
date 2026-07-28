using Microsoft.VisualStudio.TestTools.UnitTesting;
using BOOSE;
using BOOSEIde;

namespace BOOSEIdeTests
{
    [TestClass]
    public class AppIfTests
    {
        [TestMethod]
        public void If_WithTrueCondition_ShouldExecuteIfBlock()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            CommandFactory factory = new AppCommandFactory(canvas);
            AppStoredProgram program = new AppStoredProgram(canvas);
            IParser parser = new AppParser(factory, program);

            string code = @"int x = 0
if x == 0
x = 10
end if";

            // Act
            parser.ParseProgram(code);
            program.Run();

            // Assert
            Assert.AreEqual("10", program.GetVarValue("x"),
                "If block did not execute when the condition was true.");
        }

        [TestMethod]
        public void If_WithFalseCondition_AndNoElse_ShouldSkipIfBlock()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            CommandFactory factory = new AppCommandFactory(canvas);
            AppStoredProgram program = new AppStoredProgram(canvas);
            IParser parser = new AppParser(factory, program);

            string code = @"int x = 5
if x == 0
x = 10
end if";

            // Act
            parser.ParseProgram(code);
            program.Run();

            // Assert
            Assert.AreEqual("5", program.GetVarValue("x"),
                "If block executed even though the condition was false.");
        }

        [TestMethod]
        public void If_WithFalseCondition_AndElse_ShouldExecuteElseBlock()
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
        public void If_WithTrueCondition_AndElse_ShouldSkipElseBlock()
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
        public void If_WithoutCondition_ShouldThrowParserException()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            CommandFactory factory = new AppCommandFactory(canvas);
            AppStoredProgram program = new AppStoredProgram(canvas);
            IParser parser = new AppParser(factory, program);

            string code = @"if
end if";

            // Act + Assert
            var ex = Assert.ThrowsException<ParserException>(() =>
            {
                parser.ParseProgram(code);
                program.Run();
            });

            Assert.IsTrue(ex.Message.Contains("Missing boolean expression"),
                "Expected parser error for missing if condition.");
        }
    }
}