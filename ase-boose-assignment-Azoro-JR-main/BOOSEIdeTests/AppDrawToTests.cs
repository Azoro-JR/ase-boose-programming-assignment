using Microsoft.VisualStudio.TestTools.UnitTesting;
using BOOSE;
using BOOSEIde;

namespace BOOSEIdeTests
{
    [TestClass]
    public class AppDrawToTests
    {
        [TestMethod]
        public void DrawTo_Command_ShouldChangePenPositionFromInitialValues()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            CommandFactory factory = new AppCommandFactory(canvas);
            AppStoredProgram program = new AppStoredProgram(canvas);
            IParser parser = new AppParser(factory, program);

            Assert.AreEqual(0, canvas.Xpos, "Initial X position should be 0.");
            Assert.AreEqual(0, canvas.Ypos, "Initial Y position should be 0.");

            string code = "drawto 120,250";

            // Act
            parser.ParseProgram(code);
            program.Run();

            // Assert
            Assert.AreEqual(120, canvas.Xpos, "X position was not updated correctly after drawto.");
            Assert.AreEqual(250, canvas.Ypos, "Y position was not updated correctly after drawto.");
        }
    }
}