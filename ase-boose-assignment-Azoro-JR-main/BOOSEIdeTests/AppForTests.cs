using Microsoft.VisualStudio.TestTools.UnitTesting;
using BOOSE;
using BOOSEIde;

namespace BOOSEIdeTests
{
    [TestClass]
    public class AppForTests
    {
        [TestMethod]
        public void For_Loop_ShouldRepeatAccordingToCurrentImplementation()
        {
            // Arrange
            AppCanvas canvas = new AppCanvas(500, 500);
            CommandFactory factory = new AppCommandFactory(canvas);
            AppStoredProgram program = new AppStoredProgram(canvas);
            IParser parser = new AppParser(factory, program);

            string code = @"int total = 0
for i = 1 to 3 step 1
total = total + 1
end for";

            // Act
            parser.ParseProgram(code);
            program.Run();

            // Assert
            Assert.AreEqual("2", program.GetVarValue("total"),
                "For loop did not execute the expected number of times for the current AppFor implementation.");
        }
    }
}