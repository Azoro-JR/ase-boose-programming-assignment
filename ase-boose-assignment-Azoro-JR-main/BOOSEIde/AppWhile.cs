using BOOSE;

namespace BOOSEIde;

/// <summary>
/// Represents the <c>while</c> loop command in the BOOSE IDE.
/// </summary>
/// <remarks>
/// The <c>while</c> command repeatedly executes a block of code as long as
/// its boolean condition evaluates to <c>true</c>. When the condition becomes
/// <c>false</c>, execution jumps to the corresponding <c>end while</c>
/// statement.
/// </remarks>
public class AppWhile : AppConditionalCommand
{
    /// <summary>
    /// Compiles the <c>while</c> command and registers it as an active
    /// conditional block in the stored program.
    /// </summary>
    /// <remarks>
    /// During compilation, the line number of the loop is recorded and
    /// the command is pushed onto the conditional stack so it can later
    /// be matched with its corresponding <c>end while</c> statement.
    /// </remarks>
    public override void Compile()
    {
        base.Compile();
        LineNumber = Program.Count;

        AppStoredProgram appProgram = (AppStoredProgram)Program;
        appProgram.PushConditionalCommand(this);
    }

    /// <summary>
    /// Executes the <c>while</c> loop condition.
    /// </summary>
    /// <remarks>
    /// If the boolean condition evaluates to <c>false</c>, the program
    /// counter jumps to the line following the corresponding
    /// <c>end while</c> statement, effectively exiting the loop.
    /// </remarks>
    public override void Execute()
    {
        base.Execute();

        if (!BoolValue)
        {
            Program.PC = EndLineNumber;
        }
    }
}