using Microsoft.VisualStudio.TestTools.UnitTesting;
using BOOSE;
using BOOSEIde;

namespace BOOSEIdeTests
{
    [TestClass]
    public class AppRealTests
    {
        [TestMethod]
        public void Real_Declaration_WithoutAssignment_ShouldDefaultToZero()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            CommandFactory factory = new AppCommandFactory(canvas);
            AppStoredProgram program = new AppStoredProgram(canvas);
            IParser parser = new AppParser(factory, program);

            string code = "real length";

            // Act
            parser.ParseProgram(code);
            program.Run();

            // Assert
            Assert.AreEqual("0", program.GetVarValue("length"),
                "Real variable without assignment should default to 0.0.");
        }

        [TestMethod]
        public void Real_Declaration_WithAssignment_ShouldStoreCorrectDoubleValue()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            CommandFactory factory = new AppCommandFactory(canvas);
            AppStoredProgram program = new AppStoredProgram(canvas);
            IParser parser = new AppParser(factory, program);

            string code = "real length = 15.5";

            // Act
            parser.ParseProgram(code);
            program.Run();

            // Assert
            Assert.AreEqual("15.5", program.GetVarValue("length"),
                "Real variable was not assigned the correct double value.");
        }

        [TestMethod]
        public void Real_AssigningInteger_ShouldStoreAsDouble()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            CommandFactory factory = new AppCommandFactory(canvas);
            AppStoredProgram program = new AppStoredProgram(canvas);
            IParser parser = new AppParser(factory, program);

            string code = "real length = 10";

            // Act
            parser.ParseProgram(code);
            program.Run();

            // Assert
            Assert.AreEqual("10", program.GetVarValue("length"),
                "Integer assigned to real variable should be stored correctly.");
        }

        [TestMethod]
        [ExpectedException(typeof(StoredProgramException))]
        public void Real_AssigningInvalidValue_ShouldThrowException()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            CommandFactory factory = new AppCommandFactory(canvas);
            AppStoredProgram program = new AppStoredProgram(canvas);
            IParser parser = new AppParser(factory, program);

            string code = "real length = hello";

            // Act
            parser.ParseProgram(code);
            program.Run();
        }
    }
}