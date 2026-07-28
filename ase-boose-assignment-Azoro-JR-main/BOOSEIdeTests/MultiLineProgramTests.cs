using Microsoft.VisualStudio.TestTools.UnitTesting;
using BOOSE;
using BOOSEIde;

namespace BOOSEIdeTests
{
    [TestClass]
    public class MultiLineProgramTests
    {
        [TestMethod]
        public void MultiLineProgram_ShouldUpdatePenPositionCorrectly()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            CommandFactory factory = new AppCommandFactory(canvas);
            AppStoredProgram program = new AppStoredProgram(canvas);
            IParser parser = new AppParser(factory, program);

            string code = @"moveto 50,60
drawto 120,150
moveto 200,220";

            // Act
            parser.ParseProgram(code);
            program.Run();

            // Assert
            Assert.AreEqual(200, canvas.Xpos, "Final X position was not updated correctly.");
            Assert.AreEqual(220, canvas.Ypos, "Final Y position was not updated correctly.");
        }
    }
}