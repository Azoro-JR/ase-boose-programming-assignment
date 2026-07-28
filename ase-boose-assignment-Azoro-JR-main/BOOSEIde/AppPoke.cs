using BOOSE;

namespace BOOSEIde;

/// <summary>
/// Represents the <c>poke</c> array command in the BOOSE IDE.
/// </summary>
/// <remarks>
/// The <c>poke</c> command writes a value into a specific element
/// of an array. This class extends <see cref="AppArray"/> and
/// uses the base array-processing logic to update the array
/// element at the specified index.
/// </remarks>
public class AppPoke : AppArray, ICommand
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AppPoke"/> class.
    /// </summary>
    public AppPoke() { }

    /// <summary>
    /// Validates the parameters supplied to the <c>poke</c> command.
    /// </summary>
    /// <param name="parameter">
    /// The parameters specifying the array reference and value.
    /// </param>
    /// <remarks>
    /// Supported forms include:
    /// <list type="bullet">
    /// <item><description><c>poke arr i = value</c></description></item>
    /// <item><description><c>poke arr i j = value</c> (two-dimensional array)</description></item>
    /// </list>
    /// </remarks>
    /// <exception cref="CommandException">
    /// Thrown when the number of parameters is invalid.
    /// </exception>
    public override void CheckParameters(string[] parameter)
    {
        if (parameter.Length != 2 && parameter.Length != 3)
        {
            throw new CommandException("Invalid array parameters");
        }
    }

    /// <summary>
    /// Compiles the <c>poke</c> command by processing the array reference
    /// and value assignment.
    /// </summary>
    /// <remarks>
    /// The method prepares the array indices and value expression
    /// required for execution.
    /// </remarks>
    public override void Compile()
    {
        // true indicates a poke operation (write to array)
        ProcessArrayParametersCompile(true);
    }

    /// <summary>
    /// Executes the <c>poke</c> command and writes a value
    /// into the specified array element.
    /// </summary>
    /// <remarks>
    /// The array element referenced by the provided indices is updated
    /// with the evaluated value during execution.
    /// </remarks>
    public override void Execute()
    {
        // true indicates a poke operation (write to array)
        ProcessArrayParametersExecute(true);
    }

    /// <summary>
    /// Sets the stored program and parameters for the command.
    /// </summary>
    /// <param name="Program">
    /// The stored program instance that manages execution state.
    /// </param>
    /// <param name="Params">
    /// The raw parameter string associated with the command.
    /// </param>
    /// <remarks>
    /// This method delegates to the base <see cref="AppArray.Set"/>
    /// implementation to initialize command parameters.
    /// </remarks>
    public override void Set(StoredProgram Program, string Params)
    {
        base.Set(Program, Params);
    }
}