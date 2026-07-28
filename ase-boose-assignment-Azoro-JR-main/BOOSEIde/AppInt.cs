using System;
using BOOSE;

namespace BOOSEIde
{
    /// <summary>
    /// Represents an integer variable declaration and assignment
    /// within the BOOSE IDE.
    /// </summary>
    /// <remarks>
    /// This class extends the BOOSE <see cref="Evaluation"/> command to
    /// support integer variables without the restrictions imposed by
    /// the original BOOSE <c>Int</c> implementation.
    /// </remarks>
    public class AppInt : Evaluation
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AppInt"/> class.
        /// </summary>
        public AppInt() { }

        /// <summary>
        /// Compiles the integer declaration and registers the variable
        /// in the program's variable store.
        /// </summary>
        /// <remarks>
        /// After compilation, the variable is added to the program so
        /// it can be accessed and updated during execution.
        /// </remarks>
        public override void Compile()
        {
            base.Compile();
            Program.AddVariable(this);
        }

        /// <summary>
        /// Executes the integer assignment.
        /// </summary>
        /// <remarks>
        /// If no value is provided, the variable is initialized to <c>0</c>.
        /// If the evaluated expression cannot be converted to an integer,
        /// an exception is thrown.
        /// </remarks>
        /// <exception cref="StoredProgramException">
        /// Thrown when a real number is assigned to an integer variable
        /// or when the expression cannot be parsed as an integer.
        /// </exception>
        public override void Execute()
        {
            base.Execute();

            // int width -> default value 0
            if (string.IsNullOrWhiteSpace(Expression) || string.IsNullOrWhiteSpace(evaluatedExpression))
            {
                value = 0;
                Program.UpdateVariable(varName, value);
                return;
            }

            if (!int.TryParse(evaluatedExpression.Trim(), out int v))
            {
                if (double.TryParse(evaluatedExpression, out _))
                    throw new StoredProgramException("Cannot assign real value to int.");

                throw new StoredProgramException("Invalid integer value.");
            }

            value = v;
            Program.UpdateVariable(varName, value);
        }
    }
}