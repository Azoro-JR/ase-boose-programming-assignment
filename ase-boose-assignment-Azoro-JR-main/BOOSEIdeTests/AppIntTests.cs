using Microsoft.VisualStudio.TestTools.UnitTesting;
using BOOSE;
using BOOSEIde;

namespace BOOSEIdeTests
{
    [TestClass]
    public class AppIntTests
    {
        [TestMethod]
        public void Int_Declaration_WithoutAssignment_ShouldDefaultToZero()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            CommandFactory factory = new AppCommandFactory(canvas);
            AppStoredProgram program = new AppStoredProgram(canvas);
            IParser parser = new AppParser(factory, program);

            string code = "int width";

            // Act
            parser.ParseProgram(code);
            program.Run();

            // Assert
            Assert.AreEqual("0", program.GetVarValue("width"),
                "Integer variable without assignment should default to 0.");
        }

        [TestMethod]
        public void Int_Declaration_WithAssignment_ShouldStoreCorrectIntegerValue()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            CommandFactory factory = new AppCommandFactory(canvas);
            AppStoredProgram program = new AppStoredProgram(canvas);
            IParser parser = new AppParser(factory, program);

            string code = "int width = 25";

            // Act
            parser.ParseProgram(code);
            program.Run();

            // Assert
            Assert.AreEqual("25", program.GetVarValue("width"),
                "Integer variable was not assigned the correct value.");
        }

        [TestMethod]
        [ExpectedException(typeof(StoredProgramException))]
        public void Int_AssigningRealValue_ShouldThrowException()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            CommandFactory factory = new AppCommandFactory(canvas);
            AppStoredProgram program = new AppStoredProgram(canvas);
            IParser parser = new AppParser(factory, program);

            string code = "int width = 15.5";

            // Act
            parser.ParseProgram(code);
            program.Run();
        }

        [TestMethod]
        [ExpectedException(typeof(StoredProgramException))]
        public void Int_AssigningInvalidValue_ShouldThrowException()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            CommandFactory factory = new AppCommandFactory(canvas);
            AppStoredProgram program = new AppStoredProgram(canvas);
            IParser parser = new AppParser(factory, program);

            string code = "int width = hello";

            // Act
            parser.ParseProgram(code);
            program.Run();
        }
    }
}