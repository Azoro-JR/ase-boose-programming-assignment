using BOOSE;
using System;
using System.Globalization;

namespace BOOSEIde
{
    /// <summary>
    /// Represents a custom <c>for</c> loop command in the BOOSE IDE.
    /// </summary>
    /// <remarks>
    /// This command supports integer-based loop control using a start value,
    /// end value, and optional step value. During compilation, the loop is
    /// registered as a compound command. During execution, the loop variable
    /// is initialized and checked to determine whether execution should
    /// continue or exit the loop block.
    /// </remarks>
    public class AppFor : AppCompoundCommand
    {
        /// <summary>
        /// Gets or sets the name of the loop control variable.
        /// </summary>
        public string LoopVariableName { get; set; } = "";

        /// <summary>
        /// Gets or sets the starting value of the loop.
        /// </summary>
        public int From { get; set; }

        /// <summary>
        /// Gets or sets the terminating value of the loop.
        /// </summary>
        public int To { get; set; }

        /// <summary>
        /// Gets or sets the increment or decrement value applied after each iteration.
        /// </summary>
        public int Step { get; set; } = 1;

        /// <summary>
        /// Tracks whether the loop has started execution.
        /// </summary>
        private bool hasStarted = false;

        /// <summary>
        /// Validates the parameters supplied to the <c>for</c> command.
        /// </summary>
        /// <param name="parameterList">
        /// The list of parameters supplied with the command.
        /// </param>
        /// <exception cref="CommandException">
        /// Thrown when the <c>for</c> statement parameters are missing.
        /// </exception>
        public override void CheckParameters(string[] parameterList)
        {
            if (string.IsNullOrWhiteSpace(ParameterList))
            {
                throw new CommandException("Missing for parameters");
            }
        }

        /// <summary>
        /// Compiles the <c>for</c> statement by parsing its parameters,
        /// recording its line number, and registering the loop variable.
        /// </summary>
        /// <remarks>
        /// If the loop control variable does not already exist, it is created
        /// as an <see cref="AppInt"/> variable. The loop command is then pushed
        /// onto the conditional command stack for later matching with
        /// <c>end for</c>.
        /// </remarks>
        public override void Compile()
        {
            ParseForParameters(ParameterList);

            LineNumber = Program.Count;

            if (!Program.VariableExists(LoopVariableName))
            {
                AppInt loopVar = new AppInt
                {
                    VarName = LoopVariableName
                };

                Program.AddVariable(loopVar);
            }

            AppStoredProgram appProgram = (AppStoredProgram)Program;
            appProgram.PushConditionalCommand(this);
        }

        /// <summary>
        /// Executes the <c>for</c> loop command.
        /// </summary>
        /// <remarks>
        /// On first execution, the loop variable is initialized to the
        /// starting value. On subsequent executions, the current value is
        /// checked against the loop termination condition to determine
        /// whether execution should leave the loop block.
        /// </remarks>
        /// <exception cref="CommandException">
        /// Thrown when the loop control variable is invalid or when the
        /// step direction is inconsistent with the loop bounds.
        /// </exception>
        public override void Execute()
        {
            if (!hasStarted)
            {
                Program.UpdateVariable(LoopVariableName, From);
                hasStarted = true;
            }

            int currentValue;

            if (!int.TryParse(Program.GetVarValue(LoopVariableName), out currentValue))
            {
                throw new CommandException("Invalid loop control variable in for statement");
            }

            if ((From > To && Step >= 0) || (From < To && Step <= 0))
            {
                throw new CommandException("Invalid for loop step direction");
            }

            bool shouldExit =
                (Step > 0 && currentValue > To) ||
                (Step < 0 && currentValue < To);

            if (shouldExit)
            {
                Program.PC = EndLineNumber;
            }
        }

        /// <summary>
        /// Parses the raw parameter text of the <c>for</c> statement.
        /// </summary>
        /// <param name="parameterList">
        /// The raw parameter text containing the loop variable, bounds,
        /// and optional step value.
        /// </param>
        /// <remarks>
        /// Expected syntax:
        /// <c>for i = start to end step n</c>
        /// </remarks>
        /// <exception cref="CommandException">
        /// Thrown when the <c>for</c> statement syntax is invalid,
        /// the loop variable is missing, or the step value is zero.
        /// </exception>
        private void ParseForParameters(string parameterList)
        {
            if (string.IsNullOrWhiteSpace(parameterList))
            {
                throw new CommandException("Invalid for statement");
            }

            string text = parameterList.Trim();

            int equalsIndex = text.IndexOf('=');
            int toIndex = text.IndexOf(" to ", StringComparison.OrdinalIgnoreCase);
            int stepIndex = text.IndexOf(" step ", StringComparison.OrdinalIgnoreCase);

            if (equalsIndex < 0 || toIndex < 0)
            {
                throw new CommandException("For statement must be in the form: for i = start to end step n");
            }

            string varName = text.Substring(0, equalsIndex).Trim();
            string fromText;
            string toText;
            string stepText = "1";

            if (stepIndex >= 0)
            {
                fromText = text.Substring(equalsIndex + 1, toIndex - (equalsIndex + 1)).Trim();
                toText = text.Substring(toIndex + 4, stepIndex - (toIndex + 4)).Trim();
                stepText = text.Substring(stepIndex + 6).Trim();
            }
            else
            {
                fromText = text.Substring(equalsIndex + 1, toIndex - (equalsIndex + 1)).Trim();
                toText = text.Substring(toIndex + 4).Trim();
            }

            if (string.IsNullOrWhiteSpace(varName))
            {
                throw new CommandException("Missing loop variable in for statement");
            }

            LoopVariableName = varName;
            From = ResolveIntValue(fromText);
            To = ResolveIntValue(toText);
            Step = ResolveIntValue(stepText);

            if (Step == 0)
            {
                throw new CommandException("For step cannot be zero");
            }
        }

        /// <summary>
        /// Resolves a token to an integer value.
        /// </summary>
        /// <param name="token">
        /// The token to resolve. This may be an integer literal,
        /// or the name of a variable containing a numeric value.
        /// </param>
        /// <returns>
        /// The resolved integer value.
        /// </returns>
        /// <exception cref="CommandException">
        /// Thrown when the token cannot be converted into a valid integer value.
        /// </exception>
        private int ResolveIntValue(string token)
        {
            if (int.TryParse(token, NumberStyles.Any, CultureInfo.InvariantCulture, out int intValue))
            {
                return intValue;
            }

            string valueText = Program.GetVarValue(token);

            if (int.TryParse(valueText, NumberStyles.Any, CultureInfo.InvariantCulture, out intValue))
            {
                return intValue;
            }

            if (double.TryParse(valueText, NumberStyles.Any, CultureInfo.InvariantCulture, out double doubleValue))
            {
                return (int)doubleValue;
            }

            throw new CommandException("Invalid numeric value in for statement: " + token);
        }
    }
}