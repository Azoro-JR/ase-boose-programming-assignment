using Microsoft.VisualStudio.TestTools.UnitTesting;
using BOOSE;
using BOOSEIde;

namespace BOOSEIdeTests
{
    [TestClass]
    public class AppMoveToTests
    {
        [TestMethod]
        public void Moveto_Command_ShouldUpdatePenPositionVariables()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            CommandFactory factory = new AppCommandFactory(canvas);
            AppStoredProgram program = new AppStoredProgram(canvas);
            IParser parser = new AppParser(factory, program);

            string code = "moveto 120,250";

            // Act
            parser.ParseProgram(code);
            program.Run();

            // Assert
            Assert.AreEqual(120, canvas.Xpos, "X position was not updated correctly.");
            Assert.AreEqual(250, canvas.Ypos, "Y position was not updated correctly.");
        }
    }
}