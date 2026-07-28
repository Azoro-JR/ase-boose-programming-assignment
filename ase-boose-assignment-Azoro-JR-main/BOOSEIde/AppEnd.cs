using BOOSE;
using System.Linq;

namespace BOOSEIde
{
    /// <summary>
    /// Represents the <c>end</c> command used to terminate compound blocks
    /// such as <c>if</c>, <c>while</c>, <c>for</c>, and <c>method</c>.
    /// </summary>
    /// <remarks>
    /// The <c>end</c> command closes a previously opened compound command
    /// and links both commands together during compilation so the interpreter
    /// can correctly control program flow during execution.
    /// </remarks>
    public class AppEnd : AppCompoundCommand
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AppEnd"/> class.
        /// </summary>
        /// <remarks>
        /// The constructor removes restrictions inherited from the base
        /// BOOSE implementation by calling <see cref="ReduceRestrictions"/>.
        /// </remarks>
        public AppEnd()
        {
            ReduceRestrictions();
        }

        /// <summary>
        /// Validates the parameters supplied to the <c>end</c> command.
        /// </summary>
        /// <param name="parameterList">
        /// The parameters provided to the command.
        /// </param>
        /// <exception cref="CommandException">
        /// Thrown when the command does not contain exactly one parameter
        /// specifying the block type (e.g., <c>end if</c>, <c>end while</c>).
        /// </exception>
        public override void CheckParameters(string[] parameterList)
        {
            if (parameterList == null || parameterList.Length != 1)
                throw new CommandException("End command requires one parameter");
        }

        /// <summary>
        /// Compiles the <c>end</c> command and links it to its corresponding
        /// compound command.
        /// </summary>
        /// <remarks>
        /// During compilation, the command retrieves the most recent
        /// conditional command from the program stack and verifies that the
        /// block type matches the provided parameter.
        /// </remarks>
        /// <exception cref="CommandException">
        /// Thrown when there is no matching compound command or when the
        /// block type does not match the expected ending statement.
        /// </exception>
        public override void Compile()
        {
            AppStoredProgram appProgram = (AppStoredProgram)Program;

            CorrespondingCommand = appProgram.PopConditional();

            if (CorrespondingCommand == null)
                throw new CommandException("End without matching block");

            if (CorrespondingCommand is AppIf && !ParameterList.Contains("if"))
                throw new CommandException("Expected end if");

            if (CorrespondingCommand is AppWhile && !ParameterList.Contains("while"))
                throw new CommandException("Expected end while");

            if (CorrespondingCommand is AppFor && !ParameterList.Contains("for"))
                throw new CommandException("Expected end for");

            if (CorrespondingCommand is AppMethod && !ParameterList.Contains("method"))
                throw new CommandException("Expected end method");

            LineNumber = Program.Count;
            CorrespondingCommand.EndLineNumber = LineNumber;
        }

        /// <summary>
        /// Executes the <c>end</c> command and controls the flow of execution
        /// depending on the type of compound block being closed.
        /// </summary>
        /// <remarks>
        /// Different behaviors occur depending on the associated command:
        /// <list type="bullet">
        /// <item>
        /// <description>
        /// <see cref="AppWhile"/> — execution jumps back to the beginning
        /// of the loop to re-evaluate the condition.
        /// </description>
        /// </item>
        /// <item>
        /// <description>
        /// <see cref="AppFor"/> — the loop variable is incremented and the
        /// loop continues if the termination condition has not been reached.
        /// </description>
        /// </item>
        /// <item>
        /// <description>
        /// <see cref="AppMethod"/> — returns execution to the line following
        /// the original method call.
        /// </description>
        /// </item>
        /// </list>
        /// </remarks>
        public override void Execute()
        {
            if (CorrespondingCommand is AppWhile whileCommand)
            {
                Program.PC = whileCommand.LineNumber - 1;
            }
            else if (CorrespondingCommand is AppFor forCommand)
            {
                int current = int.Parse(Program.GetVarValue(forCommand.LoopVariableName));
                int next = current + forCommand.Step;

                Program.UpdateVariable(forCommand.LoopVariableName, next);

                bool continueLoop =
                    (next < forCommand.To && forCommand.Step > 0) ||
                    (next > forCommand.To && forCommand.Step < 0);

                if (continueLoop)
                    Program.PC = forCommand.LineNumber;
            }
            else if (CorrespondingCommand is AppMethod methodCommand)
            {
                AppStoredProgram appProgram = (AppStoredProgram)Program;

                appProgram.ActiveMethodCall = null;

                Program.PC = methodCommand.ReturnLineNumber;
            }
        }
    }
}