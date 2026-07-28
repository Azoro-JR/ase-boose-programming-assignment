using BOOSE;

namespace BOOSEIde;

/// <summary>
/// Represents a custom evaluation command used for variable declarations
/// and assignments within the BOOSE IDE.
/// </summary>
/// <remarks>
/// This class extends the BOOSE <see cref="Command"/> class and allows
/// evaluation of expressions that assign values to variables. It supports
/// both declarations and assignments with optional expressions.
/// </remarks>
public class AppEvaluation : Command
{
    /// <summary>
    /// Stores the expression associated with the evaluation.
    /// </summary>
    protected string expression = string.Empty;

    /// <summary>
    /// Stores the evaluated expression result after execution.
    /// </summary>
    protected string? evaluatedExpression;

    /// <summary>
    /// Stores the variable name associated with the evaluation.
    /// </summary>
    protected string? varName;

    /// <summary>
    /// Stores the numeric value assigned to the variable.
    /// </summary>
    protected double value;

    /// <summary>
    /// Indicates whether the variable is local to a method.
    /// </summary>
    private bool local;

    /// <summary>
    /// Gets or sets the expression to be evaluated.
    /// </summary>
    public string Expression
    {
        get { return expression; }
        set { expression = value; }
    }

    /// <summary>
    /// Gets or sets the variable name associated with the evaluation.
    /// </summary>
    public string VarName
    {
        get { return varName; }
        set { varName = value; }
    }

    /// <summary>
    /// Gets or sets the numeric value of the variable.
    /// </summary>
    public virtual double Value
    {
        get { return value; }
        set { this.value = value; }
    }

    /// <summary>
    /// Gets or sets a value indicating whether the variable is local
    /// to the current method scope.
    /// </summary>
    public bool Local
    {
        get { return local; }
        set { local = value; }
    }

    /// <summary>
    /// Compiles the evaluation command and extracts the variable
    /// name and expression from the parameter list.
    /// </summary>
    /// <remarks>
    /// If no assignment expression is provided, the variable is
    /// initialized with a default value of <c>0.0</c>.
    /// </remarks>
    public override void Compile()
    {
        base.Compile();

        // Split parameters by '='
        string[] parts = ParameterList.Split('=');

        VarName = parts[0].Trim();

        if (parts.Length == 1)
        {
            // No assignment provided → default to 0.0
            value = 0.0;
            Expression = string.Empty;
        }
        else
        {
            Expression = ProcessExpression(ParameterList).Trim();
        }
    }

    /// <summary>
    /// Executes the evaluation command and computes the result
    /// of the expression if necessary.
    /// </summary>
    /// <remarks>
    /// If the expression contains arithmetic operations, the
    /// interpreter evaluates it using the program's expression
    /// evaluation mechanism.
    /// </remarks>
    public override void Execute()
    {
        string result = Expression;

        if (Program.IsExpression(result))
        {
            result = Program.EvaluateExpression(Expression)
                            .Trim()
                            .ToLower();
        }

        evaluatedExpression = result;
    }

    /// <summary>
    /// Validates parameters for the evaluation command.
    /// </summary>
    /// <param name="parameterList">
    /// The parameters provided to the command.
    /// </param>
    /// <remarks>
    /// This implementation does not perform parameter validation
    /// and allows derived classes to define their own rules.
    /// </remarks>
    public override void CheckParameters(string[] parameterList)
    {
        // No parameter validation here
    }

    /// <summary>
    /// Processes the assignment expression from the input string.
    /// </summary>
    /// <param name="input">
    /// The raw command input containing the assignment expression.
    /// </param>
    /// <returns>
    /// The extracted expression to evaluate.
    /// </returns>
    /// <exception cref="VarException">
    /// Thrown when the variable declaration syntax is invalid.
    /// </exception>
    public virtual string ProcessExpression(string input)
    {
        Expression = string.Empty;

        string[] parts = input.Split('=');

        if (parts.Length < 2)
        {
            throw new VarException("Invalid variable declaration.");
        }

        return parts[1];
    }
}