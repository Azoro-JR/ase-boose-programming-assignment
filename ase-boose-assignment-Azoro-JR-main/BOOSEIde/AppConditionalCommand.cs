using BOOSE;

namespace BOOSEIde;

/// <summary>
/// Represents a base class for conditional commands in the BOOSE IDE.
/// </summary>
/// <remarks>
/// This class extends <see cref="AppBoolean"/> and provides additional
/// properties required to control program flow for conditional structures
/// such as <c>if</c>, <c>while</c>, and <c>for</c>.
///
/// Conditional commands store the location of the command itself and the
/// line number where the conditional block ends. These values are used by
/// the interpreter to jump between commands during execution.
/// </remarks>
public class AppConditionalCommand : AppBoolean
{
    /// <summary>
    /// Gets or sets the line number of the conditional command
    /// within the stored program.
    /// </summary>
    /// <remarks>
    /// This value is used by the interpreter to determine where the
    /// conditional command appears in the program sequence.
    /// </remarks>
    public int LineNumber { get; set; } = -1;

    /// <summary>
    /// Gets or sets the line number where the conditional block ends.
    /// </summary>
    /// <remarks>
    /// The interpreter uses this value to jump to the correct location
    /// when a conditional expression evaluates to false.
    /// </remarks>
    public int EndLineNumber { get; set; } = -1;
}