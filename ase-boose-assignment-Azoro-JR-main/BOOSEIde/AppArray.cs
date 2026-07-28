using BOOSE;

namespace BOOSEIde;

/// <summary>
/// Represents a custom BOOSE array command implementation used within the BOOSE IDE.
/// Extends the base <see cref="BOOSE.Array"/> functionality and supports array
/// declaration as well as peek and poke operations during compilation.
/// </summary>
public class AppArray : BOOSE.Array, ICommand
{
    /// <summary>
    /// Validates the parameters supplied for an array declaration.
    /// </summary>
    /// <param name="parameterList">
    /// An array of parameter values provided to the command.
    /// </param>
    /// <exception cref="CommandException">
    /// Thrown when the number of supplied parameters is not valid for an array declaration.
    /// </exception>
    public override void CheckParameters(string[] parameterList)
    {
        base.Parameters = base.ParameterList.Trim().Split(' ');
        if (base.Parameters.Length != 3 && base.Parameters.Length != 4)
        {
            throw new CommandException("Invalid array declaration");
        }
    }

    /// <summary>
    /// Processes the array parameters during compilation for either a peek or poke operation.
    /// </summary>
    /// <param name="peekOrPoke">
    /// A value indicating the type of operation being compiled.
    /// <c>true</c> for poke operations and <c>false</c> for peek operations.
    /// </param>
    /// <remarks>
    /// For a poke operation, the value is assigned into an array location.
    /// For a peek operation, a value is retrieved from an array location and stored in a variable.
    /// </remarks>
    /// <exception cref="CommandException">
    /// Thrown when the array parameters are invalid or when the referenced array does not exist.
    /// </exception>
    protected override void ProcessArrayParametersCompile(bool peekOrPoke)
    {
        int index;
        int index2;

        // Peek is false, Poke is true.
        if (peekOrPoke)
        {
            // When Poke is called e.g. poke x 0 = 10
            // index2 takes reference to the array element i.e. x 0
            // index takes the value of the array element i.e. 10
            index = 1;
            index2 = 0;
        }
        else
        {
            // When Peek is called e.g. peek y = x 0
            // index takes reference to the array element i.e. y
            // index2 takes the value of the array element i.e. x 0
            index = 0;
            index2 = 1;
        }

        string[] elements = base.parameterList.Split('=');
        string[] valueRef = elements[index2].Trim().Split(' ');

        if (elements.Length < 2 || valueRef.Length < 1)
        {
            throw new CommandException("Invalid array parameters");
        }

        base.varName = valueRef[0].Trim();
        if (!base.Program.VariableExists(base.varName))
        {
            throw new CommandException("No such array");
        }

        base.peekVar = base.pokeValue = elements[index].Trim();

        base.rowS = valueRef[1];
        if (valueRef.Length == 3)
        {
            base.columnS = valueRef[2];
        }
    }
}