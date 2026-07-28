using BOOSE;

namespace BOOSEIde
{
    /// <summary>
    /// Represents the <c>else</c> command in the BOOSE IDE.
    /// </summary>
    /// <remarks>
    /// This command is used as part of an <c>if</c> conditional structure.
    /// It separates the true branch from the false branch of an <c>if</c> block.
    /// The command must appear between an <c>if</c> and a corresponding
    /// <c>end if</c> statement.
    /// </remarks>
    public class AppElse : AppCompoundCommand
    {
        /// <summary>
        /// Validates that the <c>else</c> command does not receive parameters.
        /// </summary>
        /// <param name="parameterList">
        /// The list of parameters provided with the command.
        /// </param>
        /// <exception cref="CommandException">
        /// Thrown if any parameters are supplied to the <c>else</c> command.
        /// </exception>
        public override void CheckParameters(string[] parameterList)
        {
            if (parameterList != null && parameterList.Length > 0)
            {
                throw new CommandException("Else does not take parameters");
            }
        }

        /// <summary>
        /// Compiles the <c>else</c> command and links it to its corresponding
        /// <c>if</c> command.
        /// </summary>
        /// <remarks>
        /// During compilation, the command retrieves the last conditional
        /// command from the program stack and verifies that it is an
        /// <see cref="AppIf"/> command. The line number of the <c>else</c>
        /// block is recorded so the interpreter can correctly jump between
        /// branches during execution.
        /// </remarks>
        /// <exception cref="CommandException">
        /// Thrown if the <c>else</c> statement does not have a matching
        /// <c>if</c> command.
        /// </exception>
        public override void Compile()
        {
            AppStoredProgram appProgram = (AppStoredProgram)Program;

            CorrespondingCommand = appProgram.PopConditional();

            if (CorrespondingCommand == null || CorrespondingCommand is not AppIf ifCommand)
            {
                throw new CommandException("Else without matching if");
            }

            ifCommand.ElseLineNumber = Program.Count;

            // Push it back so "end if" can still close it
            appProgram.PushConditionalCommand(ifCommand);
        }

        /// <summary>
        /// Executes the <c>else</c> command.
        /// </summary>
        /// <remarks>
        /// If the program execution reaches the <c>else</c> statement after
        /// the true branch of the <c>if</c> has already executed, the program
        /// counter jumps to the end of the conditional block to skip the
        /// false branch.
        /// </remarks>
        public override void Execute()
        {
            if (CorrespondingCommand is AppIf ifCommand)
            {
                Program.PC = ifCommand.EndLineNumber;
            }
        }
    }
}