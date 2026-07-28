using BOOSE;

namespace BOOSEIde
{
    /// <summary>
    /// Represents the <c>write</c> command in the BOOSE IDE.
    /// </summary>
    /// <remarks>
    /// The <c>write</c> command evaluates an expression or string and
    /// displays the result on the drawing canvas as text. The output
    /// appears at the current cursor position and advances downward
    /// after each write operation.
    /// </remarks>
    public class AppWrite : Evaluation
    {
        /// <summary>
        /// Canvas used to render text output.
        /// </summary>
        private readonly AppCanvas canvas;

        /// <summary>
        /// Initializes a new instance of the <see cref="AppWrite"/> class.
        /// </summary>
        /// <param name="canvas">
        /// The canvas where text will be displayed.
        /// </param>
        public AppWrite(AppCanvas canvas)
        {
            this.canvas = canvas;
        }

        /// <summary>
        /// Executes the <c>write</c> command.
        /// </summary>
        /// <remarks>
        /// The command evaluates the provided expression using the stored
        /// program context and then writes the resulting text to the canvas.
        /// </remarks>
        public override void Execute()
        {
            evaluatedExpression =
                Program.EvaluateExpressionWithString(Parameters[0]);

            canvas.WriteText(evaluatedExpression);
        }

        /// <summary>
        /// Validates the parameters supplied to the <c>write</c> command.
        /// </summary>
        /// <param name="parameter">
        /// The parameters containing the expression or text to display.
        /// </param>
        /// <exception cref="CommandException">
        /// Thrown when the command is called without parameters.
        /// </exception>
        public override void CheckParameters(string[] parameter)
        {
            if (parameter.Length < 1)
                throw new CommandException("Write requires one parameter.");
        }
    }
}