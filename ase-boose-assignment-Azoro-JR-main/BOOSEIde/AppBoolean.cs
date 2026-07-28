using BOOSE;
using System;
using System.Globalization;

namespace BOOSEIde
{
    /// <summary>
    /// Provides a custom boolean evaluation command for the BOOSE IDE.
    /// This class extends the BOOSE <see cref="Evaluation"/> command to support
    /// boolean expressions used in conditional statements such as <c>if</c>,
    /// <c>while</c>, and <c>for</c>.
    /// </summary>
    /// <remarks>
    /// The default BOOSE <see cref="Evaluation"/> class is designed primarily for
    /// arithmetic assignments. This implementation overrides compilation and
    /// execution behavior to properly evaluate boolean expressions without
    /// collapsing comparison operators.
    /// </remarks>
    public class AppBoolean : Evaluation
    {
        /// <summary>
        /// Gets or sets the evaluated boolean value of the expression.
        /// </summary>
        public bool BoolValue { get; set; }

        /// <summary>
        /// Validates the parameters provided for the boolean command.
        /// </summary>
        /// <param name="parameterList">
        /// The list of parameters supplied to the command.
        /// </param>
        /// <exception cref="CommandException">
        /// Thrown when the boolean expression is missing.
        /// </exception>
        public override void CheckParameters(string[] parameterList)
        {
            if (parameterList == null || parameterList.Length == 0)
            {
                throw new CommandException("Missing boolean expression");
            }
        }

        /// <summary>
        /// Compiles the boolean expression from the provided parameter list.
        /// </summary>
        /// <remarks>
        /// The base <see cref="Evaluation.Compile"/> method is intentionally
        /// not called because it is designed for variable assignments rather
        /// than boolean expressions.
        /// </remarks>
        /// <exception cref="CommandException">
        /// Thrown when the expression is missing or empty.
        /// </exception>
        public override void Compile()
        {
            if (string.IsNullOrWhiteSpace(ParameterList))
            {
                throw new CommandException("Missing boolean expression");
            }

            Expression = ParameterList.Trim();
        }

        /// <summary>
        /// Executes the boolean expression and stores the result.
        /// </summary>
        /// <remarks>
        /// This method overrides the base execution behavior to avoid
        /// BOOSE collapsing comparison expressions into numeric values.
        /// </remarks>
        /// <exception cref="CommandException">
        /// Thrown when the expression cannot be evaluated.
        /// </exception>
        public override void Execute()
        {
            string expr = Expression;

            if (string.IsNullOrWhiteSpace(expr))
            {
                throw new CommandException("Missing boolean expression");
            }

            expr = expr.Trim();

            if (expr.Equals("true", StringComparison.OrdinalIgnoreCase))
            {
                value = 1;
                BoolValue = true;
                return;
            }

            if (expr.Equals("false", StringComparison.OrdinalIgnoreCase))
            {
                value = 0;
                BoolValue = false;
                return;
            }

            if (expr == "1")
            {
                value = 1;
                BoolValue = true;
                return;
            }

            if (expr == "0")
            {
                value = 0;
                BoolValue = false;
                return;
            }

            BoolValue = EvaluateCondition(expr);
            value = BoolValue ? 1 : 0;
        }

        /// <summary>
        /// Evaluates a conditional comparison expression.
        /// </summary>
        /// <param name="expr">
        /// The boolean comparison expression to evaluate.
        /// </param>
        /// <returns>
        /// <c>true</c> if the comparison evaluates to true; otherwise <c>false</c>.
        /// </returns>
        /// <exception cref="CommandException">
        /// Thrown when the expression contains an invalid comparison.
        /// </exception>
        protected bool EvaluateCondition(string expr)
        {
            string[] operators = { ">=", "<=", "!=", "==", ">", "<" };

            foreach (string op in operators)
            {
                int index = expr.IndexOf(op, StringComparison.Ordinal);
                if (index > -1)
                {
                    string leftPart = expr.Substring(0, index).Trim();
                    string rightPart = expr.Substring(index + op.Length).Trim();

                    double left = ResolveNumericValue(leftPart);
                    double right = ResolveNumericValue(rightPart);

                    switch (op)
                    {
                        case ">": return left > right;
                        case "<": return left < right;
                        case ">=": return left >= right;
                        case "<=": return left <= right;
                        case "==": return Math.Abs(left - right) < 0.000001;
                        case "!=": return Math.Abs(left - right) >= 0.000001;
                    }
                }
            }

            throw new CommandException("Invalid boolean expression: " + expr);
        }

        /// <summary>
        /// Resolves a token into a numeric value.
        /// </summary>
        /// <param name="token">
        /// The numeric literal or variable name to resolve.
        /// </param>
        /// <returns>
        /// The numeric value of the token.
        /// </returns>
        /// <exception cref="CommandException">
        /// Thrown when the token cannot be converted into a numeric value.
        /// </exception>
        protected double ResolveNumericValue(string token)
        {
            if (double.TryParse(token, NumberStyles.Any, CultureInfo.InvariantCulture, out double number))
            {
                return number;
            }

            string varValue = Program.GetVarValue(token);

            if (double.TryParse(varValue, NumberStyles.Any, CultureInfo.InvariantCulture, out number))
            {
                return number;
            }

            throw new CommandException("Invalid value in boolean expression: " + token);
        }
    }
}