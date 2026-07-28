using BOOSE;

namespace BOOSEIde;

/// <summary>
/// Represents the <c>if</c> conditional command in the BOOSE IDE.
/// </summary>
/// <remarks>
/// The <c>if</c> command evaluates a boolean expression and determines
/// whether the following block of code should execute. If the condition
/// evaluates to <c>false</c>, execution jumps to the <c>else</c> block
/// (if present) or directly to the corresponding <c>end if</c>.
/// </remarks>
public class AppIf : AppCompoundCommand
{
    /// <summary>
    /// Gets or sets the line number where the <c>else</c> block begins.
    /// </summary>
    /// <remarks>
    /// If an <c>else</c> statement exists for this conditional block,
    /// this property stores its location so execution can jump to it
    /// when the condition evaluates to false.
    /// </remarks>
    public int ElseLineNumber { get; set; } = -1;

    /// <summary>
    /// Validates the parameters supplied to the <c>if</c> command.
    /// </summary>
    /// <param name="parameterList">
    /// The list of parameters containing the boolean condition.
    /// </param>
    /// <exception cref="CommandException">
    /// Thrown when the <c>if</c> condition is missing.
    /// </exception>
    public override void CheckParameters(string[] parameterList)
    {
        if (parameterList == null || parameterList.Length == 0)
        {
            throw new CommandException("Missing if condition");
        }
    }

    /// <summary>
    /// Compiles the <c>if</c> command and registers it as an active
    /// conditional block in the stored program.
    /// </summary>
    /// <remarks>
    /// The command records its position in the program and pushes
    /// itself onto the conditional command stack so that matching
    /// <c>else</c> and <c>end if</c> statements can be linked during
    /// compilation.
    /// </remarks>
    public override void Compile()
    {
        base.Compile();
        LineNumber = Program.Count;

        AppStoredProgram appProgram = (AppStoredProgram)Program;
        appProgram.PushConditionalCommand(this);
    }

    /// <summary>
    /// Executes the <c>if</c> command by evaluating the boolean condition.
    /// </summary>
    /// <remarks>
    /// If the condition evaluates to <c>false</c>, execution jumps to
    /// the corresponding <c>else</c> block if one exists; otherwise,
    /// execution skips directly to the matching <c>end if</c>.
    /// </remarks>
    public override void Execute()
    {
        base.Execute();

        if (!BoolValue)
        {
            if (ElseLineNumber >= 0)
            {
                Program.PC = ElseLineNumber;
            }
            else
            {
                Program.PC = EndLineNumber;
            }
        }
    }
}