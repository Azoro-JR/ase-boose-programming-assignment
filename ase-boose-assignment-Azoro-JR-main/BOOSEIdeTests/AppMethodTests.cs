using Microsoft.VisualStudio.TestTools.UnitTesting;
using BOOSE;
using BOOSEIde;

namespace BOOSEIdeTests
{
    [TestClass]
    public class AppMethodTests
    {
        [TestMethod]
        public void Method_Declaration_ShouldBeSkipped_DuringNormalExecution()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            CommandFactory factory = new AppCommandFactory(canvas);
            AppStoredProgram program = new AppStoredProgram(canvas);
            IParser parser = new AppParser(factory, program);

            string code = @"int x = 1
method int addOne int n
x = 99
end method
x = 2";

            // Act
            parser.ParseProgram(code);
            program.Run();

            // Assert
            Assert.AreEqual("2", program.GetVarValue("x"),
                "Method body should be skipped during normal top-down execution.");
        }

        [TestMethod]
        public void Method_WithValidDeclaration_ShouldRegisterReturnVariable()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            CommandFactory factory = new AppCommandFactory(canvas);
            AppStoredProgram program = new AppStoredProgram(canvas);
            IParser parser = new AppParser(factory, program);

            string code = @"method int area int width, int height
end method";

            // Act
            parser.ParseProgram(code);
            program.Run();

            // Assert
            Assert.IsTrue(program.VariableExists("area"),
                "Method return variable should be created using the method name.");
            Assert.IsTrue(program.VariableExists("width"),
                "First method parameter variable should be created.");
            Assert.IsTrue(program.VariableExists("height"),
                "Second method parameter variable should be created.");
        }

        [TestMethod]
        public void Method_WithoutDeclaration_ShouldThrowParserException()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            CommandFactory factory = new AppCommandFactory(canvas);
            AppStoredProgram program = new AppStoredProgram(canvas);
            IParser parser = new AppParser(factory, program);

            string code = @"method
end method";

            // Act + Assert
            var ex = Assert.ThrowsException<ParserException>(() =>
            {
                parser.ParseProgram(code);
                program.Run();
            });

            StringAssert.Contains(ex.Message, "method");
        }

        [TestMethod]
        public void Method_WithInvalidDeclaration_ShouldThrowParserException()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            CommandFactory factory = new AppCommandFactory(canvas);
            AppStoredProgram program = new AppStoredProgram(canvas);
            IParser parser = new AppParser(factory, program);

            string code = @"method int
end method";

            // Act + Assert
            var ex = Assert.ThrowsException<ParserException>(() =>
            {
                parser.ParseProgram(code);
                program.Run();
            });

            StringAssert.Contains(ex.Message, "Invalid method declaration");
        }

        [TestMethod]
        public void Method_WithInvalidParameter_ShouldThrowParserException()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            CommandFactory factory = new AppCommandFactory(canvas);
            AppStoredProgram program = new AppStoredProgram(canvas);
            IParser parser = new AppParser(factory, program);

            string code = @"method int area int width, height
end method";

            // Act + Assert
            var ex = Assert.ThrowsException<ParserException>(() =>
            {
                parser.ParseProgram(code);
                program.Run();
            });

            StringAssert.Contains(ex.Message, "Invalid method parameter");
        }

        [TestMethod]
        public void Method_WithUnsupportedReturnType_ShouldThrowParserException()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            CommandFactory factory = new AppCommandFactory(canvas);
            AppStoredProgram program = new AppStoredProgram(canvas);
            IParser parser = new AppParser(factory, program);

            string code = @"method string greet int x
end method";

            // Act + Assert
            var ex = Assert.ThrowsException<ParserException>(() =>
            {
                parser.ParseProgram(code);
                program.Run();
            });

            StringAssert.Contains(ex.Message, "Unsupported method variable type");
        }

        [TestMethod]
        public void Method_WithUnsupportedParameterType_ShouldThrowParserException()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            CommandFactory factory = new AppCommandFactory(canvas);
            AppStoredProgram program = new AppStoredProgram(canvas);
            IParser parser = new AppParser(factory, program);

            string code = @"method int calc string value
end method";

            // Act + Assert
            var ex = Assert.ThrowsException<ParserException>(() =>
            {
                parser.ParseProgram(code);
                program.Run();
            });

            StringAssert.Contains(ex.Message, "Unsupported method variable type");
        }
    }
}