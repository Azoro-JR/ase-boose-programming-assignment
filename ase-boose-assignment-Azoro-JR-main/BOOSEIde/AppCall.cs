using BOOSE;
using System;
using System.Globalization;
using System.Linq;

namespace BOOSEIde
{
    /// <summary>
    /// Represents a method call command in the BOOSE IDE.
    /// Handles compilation and execution of user-defined method calls,
    /// including argument binding and program counter redirection.
    /// </summary>
    public class AppCall : AppCompoundCommand
    {
        /// <summary>
        /// Stores the name of the method to call.
        /// </summary>
        private string methodName = "";

        /// <summary>
        /// Stores the raw argument text supplied to the method call.
        /// </summary>
        private string argumentText = "";

        /// <summary>
        /// Validates the parameters supplied for the method call.
        /// </summary>
        /// <param name="parameterList">
        /// The list of parameters passed to the call command.
        /// </param>
        /// <exception cref="CommandException">
        /// Thrown when the method call is missing.
        /// </exception>
        public override void CheckParameters(string[] parameterList)
        {
            if (parameterList == null || parameterList.Length == 0)
            {
                throw new CommandException("Missing method call");
            }
        }

        /// <summary>
        /// Compiles the method call by extracting the method name
        /// and its argument text from the parameter list.
        /// </summary>
        /// <exception cref="CommandException">
        /// Thrown when the call statement is invalid.
        /// </exception>
        public override void Compile()
        {
            // IMPORTANT: store the line number of the call itself
            LineNumber = Program.Count;

            string[] parts = ParameterList
                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 1)
            {
                throw new CommandException("Invalid call statement");
            }

            methodName = parts[0].Trim();
            argumentText = string.Join(" ", parts.Skip(1));
        }

        /// <summary>
        /// Executes the method call by resolving the target method,
        /// validating and assigning arguments, and redirecting execution
        /// to the method body.
        /// </summary>
        /// <exception cref="CommandException">
        /// Thrown when the number of arguments is incorrect, a method parameter
        /// is invalid, or an unsupported variable type is encountered.
        /// </exception>
        public override void Execute()
        {
            AppStoredProgram appProgram = (AppStoredProgram)Program;
            AppMethod method = appProgram.GetAppMethod(methodName);

            string[] localVariables = method.LocalVariables;
            string[] arguments = string.IsNullOrWhiteSpace(argumentText)
                ? System.Array.Empty<string>()
                : argumentText.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (localVariables.Length != arguments.Length)
            {
                throw new CommandException("Incorrect number of arguments");
            }

            EnsureVariableExists(method.Type, method.MethodName);

            for (int i = 0; i < localVariables.Length; i++)
            {
                string[] localParts = localVariables[i]
                    .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                if (localParts.Length < 2)
                {
                    throw new CommandException("Invalid method parameter");
                }

                string variableType = localParts[0].Trim();
                string variableName = localParts[1].Trim();

                EnsureVariableExists(variableType, variableName);
                AssignArgumentValue(variableType, variableName, arguments[i]);
            }

            method.ReturnLineNumber = LineNumber;

            // Jump so the next executed line is the first line inside the method body
            Program.PC = method.LineNumber;
        }

        /// <summary>
        /// Ensures that a variable with the specified type and name exists
        /// in the current program.
        /// </summary>
        /// <param name="type">
        /// The declared variable type.
        /// </param>
        /// <param name="name">
        /// The variable name.
        /// </param>
        /// <exception cref="CommandException">
        /// Thrown when the variable type is not supported.
        /// </exception>
        private void EnsureVariableExists(string type, string name)
        {
            if (Program.VariableExists(name))
            {
                return;
            }

            switch (type.ToLower())
            {
                case "int":
                    Program.AddVariable(new AppInt { VarName = name });
                    break;

                case "real":
                    Program.AddVariable(new AppReal { VarName = name });
                    break;

                default:
                    throw new CommandException("Unsupported variable type");
            }
        }

        /// <summary>
        /// Assigns a resolved argument value to a method parameter variable.
        /// </summary>
        /// <param name="type">
        /// The parameter type.
        /// </param>
        /// <param name="name">
        /// The parameter variable name.
        /// </param>
        /// <param name="token">
        /// The argument token to resolve and assign.
        /// </param>
        /// <exception cref="CommandException">
        /// Thrown when the argument type is not supported.
        /// </exception>
        private void AssignArgumentValue(string type, string name, string token)
        {
            switch (type.ToLower())
            {
                case "int":
                    Program.UpdateVariable(name, ResolveInt(token));
                    break;

                case "real":
                    Program.UpdateVariable(name, ResolveReal(token));
                    break;

                default:
                    throw new CommandException("Unsupported argument type");
            }
        }

        /// <summary>
        /// Resolves a token into an integer value.
        /// </summary>
        /// <param name="token">
        /// The token to resolve, which may be a numeric literal or variable name.
        /// </param>
        /// <returns>
        /// The resolved integer value.
        /// </returns>
        /// <exception cref="CommandException">
        /// Thrown when the token cannot be resolved to an integer value.
        /// </exception>
        private int ResolveInt(string token)
        {
            if (int.TryParse(token, NumberStyles.Any, CultureInfo.InvariantCulture, out int value))
            {
                return value;
            }

            string valueText = Program.GetVarValue(token);

            if (int.TryParse(valueText, NumberStyles.Any, CultureInfo.InvariantCulture, out value))
            {
                return value;
            }

            if (double.TryParse(valueText, NumberStyles.Any, CultureInfo.InvariantCulture, out double realValue))
            {
                return (int)realValue;
            }

            throw new CommandException("Invalid int argument: " + token);
        }

        /// <summary>
        /// Resolves a token into a real number value.
        /// </summary>
        /// <param name="token">
        /// The token to resolve, which may be a numeric literal or variable name.
        /// </param>
        /// <returns>
        /// The resolved real number value.
        /// </returns>
        /// <exception cref="CommandException">
        /// Thrown when the token cannot be resolved to a real number value.
        /// </exception>
        private double ResolveReal(string token)
        {
            if (double.TryParse(token, NumberStyles.Any, CultureInfo.InvariantCulture, out double value))
            {
                return value;
            }

            string valueText = Program.GetVarValue(token);

            if (double.TryParse(valueText, NumberStyles.Any, CultureInfo.InvariantCulture, out value))
            {
                return value;
            }

            throw new CommandException("Invalid real argument: " + token);
        }
    }
}