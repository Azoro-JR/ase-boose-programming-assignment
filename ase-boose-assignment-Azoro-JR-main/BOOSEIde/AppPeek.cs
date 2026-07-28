using BOOSE;

namespace BOOSEIde;

/// <summary>
/// Represents the <c>peek</c> array command in the BOOSE IDE.
/// </summary>
/// <remarks>
/// The <c>peek</c> command retrieves a value from an array element and
/// stores it in a variable. This class extends <see cref="AppArray"/>
/// and uses the base array processing methods to read values from the
/// specified array index.
/// </remarks>
public class AppPeek : AppArray, ICommand
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AppPeek"/> class.
    /// </summary>
    public AppPeek() { }

    /// <summary>
    /// Validates the parameters supplied to the <c>peek</c> command.
    /// </summary>
    /// <param name="Parameters">
    /// The parameters specifying the variable and array element.
    /// </param>
    /// <remarks>
    /// The command supports two forms:
    /// <list type="bullet">
    /// <item><description><c>peek x = arr i</c></description></item>
    /// <item><description><c>peek x = arr i j</c> (for two-dimensional arrays)</description></item>
    /// </list>
    /// </remarks>
    /// <exception cref="CommandException">
    /// Thrown when the number of parameters is invalid.
    /// </exception>
    public override void CheckParameters(string[] Parameters)
    {
        if (Parameters.Length != 2 && Parameters.Length != 3)
        {
            throw new CommandException("Invalid array parameters");
        }
    }

    /// <summary>
    /// Compiles the <c>peek</c> command by processing the array reference.
    /// </summary>
    /// <remarks>
    /// The method prepares the array indices and variable reference
    /// required to retrieve the value during execution.
    /// </remarks>
    public override void Compile()
    {
        // false indicates a peek operation (read from array)
        ProcessArrayParametersCompile(false);
    }

    /// <summary>
    /// Executes the <c>peek</c> command and retrieves the value from
    /// the specified array element.
    /// </summary>
    /// <remarks>
    /// After retrieving the value from the array, the result is assigned
    /// to the destination variable based on the array type.
    /// </remarks>
    /// <exception cref="CommandException">
    /// Thrown when the array type is unsupported.
    /// </exception>
    public override void Execute()
    {
        // false indicates a peek operation (read from array)
        ProcessArrayParametersExecute(false);

        switch (base.type)
        {
            case "int":
                base.Program.UpdateVariable(base.peekVar, base.valueInt);
                break;

            case "real":
                base.Program.UpdateVariable(base.peekVar, base.valueReal);
                break;

            default:
                throw new CommandException("Invalid array type");
        }
    }
}