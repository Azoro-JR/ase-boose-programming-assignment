using BOOSE;

namespace BOOSEIde
{
    /// <summary>
    /// Represents a real (floating-point) variable declaration and assignment
    /// in the BOOSE IDE.
    /// </summary>
    /// <remarks>
    /// This class extends the BOOSE <see cref="Evaluation"/> command to support
    /// double-precision values. Unlike integer variables, real variables allow
    /// decimal values and are stored using a <see cref="double"/> type.
    /// </remarks>
    public class AppReal : Evaluation
    {
        /// <summary>
        /// Gets or sets the numeric value of the real variable.
        /// </summary>
        public double RealValue { get; set; }

        /// <summary>
        /// Compiles the real variable declaration and registers it in the program.
        /// </summary>
        /// <remarks>
        /// After compilation, the variable is added to the stored program so that
        /// it can be referenced and updated during execution.
        /// </remarks>
        public override void Compile()
        {
            base.Compile();
            Program.AddVariable(this);
        }

        /// <summary>
        /// Executes the real variable assignment.
        /// </summary>
        /// <remarks>
        /// If the declaration does not include a value, the variable is initialized
        /// with a default value of <c>0.0</c>. Otherwise, the evaluated expression
        /// is converted to a <see cref="double"/> and stored.
        /// </remarks>
        /// <exception cref="StoredProgramException">
        /// Thrown when the evaluated expression cannot be converted to a real number.
        /// </exception>
        public override void Execute()
        {
            base.Execute();

            // If empty declaration → default 0.0
            if (string.IsNullOrWhiteSpace(evaluatedExpression))
            {
                RealValue = 0.0;
            }
            else
            {
                if (!double.TryParse(evaluatedExpression, out double result))
                    throw new StoredProgramException("Invalid real value.");

                RealValue = result;
            }

            // IMPORTANT: Use double overload
            Program.UpdateVariable(varName, RealValue);
        }

        /// <summary>
        /// Returns a string representation of the real variable.
        /// </summary>
        /// <returns>
        /// A formatted string containing the variable name and value.
        /// </returns>
        public override string ToString()
        {
            return $"Real variable: {VarName} = {RealValue}";
        }
    }
}