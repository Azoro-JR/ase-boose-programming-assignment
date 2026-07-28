using BOOSE;
using System;
using System.Collections.Generic;

namespace BOOSEIde
{
    /// <summary>
    /// Represents a user-defined method declaration in the BOOSE IDE.
    /// </summary>
    /// <remarks>
    /// The <c>method</c> command defines a reusable block of code that can
    /// be executed using the <c>call</c> command. During normal sequential
    /// program execution the method body is skipped. When invoked through
    /// a call command, execution jumps to the method body and returns when
    /// the corresponding <c>end method</c> is reached.
    /// </remarks>
    public class AppMethod : AppCompoundCommand
    {
        /// <summary>
        /// Gets or sets the name of the method.
        /// </summary>
        public string MethodName { get; set; } = "";

        /// <summary>
        /// Gets or sets the return type of the method.
        /// </summary>
        /// <remarks>
        /// The return value is stored in a variable that shares the same
        /// name as the method.
        /// </remarks>
        public string Type { get; set; } = "";

        /// <summary>
        /// Gets or sets the list of method parameters.
        /// </summary>
        /// <remarks>
        /// Each parameter is stored as a string in the form:
        /// <c>"type name"</c>.
        /// </remarks>
        public string[] LocalVariables { get; set; } = System.Array.Empty<string>();

        /// <summary>
        /// Gets or sets the line number to return to after the method call finishes.
        /// </summary>
        public int ReturnLineNumber { get; set; } = -1;

        /// <summary>
        /// Validates the parameters supplied to the method declaration.
        /// </summary>
        /// <param name="parameterList">
        /// The parameters defining the method signature.
        /// </param>
        /// <exception cref="CommandException">
        /// Thrown when the method declaration is missing or invalid.
        /// </exception>
        public override void CheckParameters(string[] parameterList)
        {
            if (string.IsNullOrWhiteSpace(ParameterList))
                throw new CommandException("Missing method declaration");
        }

        /// <summary>
        /// Compiles the method declaration.
        /// </summary>
        /// <remarks>
        /// The method signature is parsed to determine the method name,
        /// return type, and parameters. The method is then registered
        /// in the stored program so it can be called later.
        /// </remarks>
        public override void Compile()
        {
            ParseMethodSignature(ParameterList);
            LineNumber = Program.Count;

            EnsureMethodVariablesExist();

            AppStoredProgram appProgram = (AppStoredProgram)Program;
            appProgram.PushConditionalCommand(this);
            appProgram.AddAppMethod(this);
        }

        /// <summary>
        /// Executes the method declaration during normal program flow.
        /// </summary>
        /// <remarks>
        /// When the interpreter encounters a method declaration during
        /// sequential execution, the method body is skipped by jumping
        /// directly to the corresponding <c>end method</c>.
        /// </remarks>
        public override void Execute()
        {
            // Normal top-down execution skips method body
            Program.PC = EndLineNumber;
        }

        /// <summary>
        /// Ensures that all variables required by the method exist.
        /// </summary>
        /// <remarks>
        /// This includes the return variable and all parameter variables.
        /// Parameter variables are marked as local variables.
        /// </remarks>
        private void EnsureMethodVariablesExist()
        {
            // Return variable uses method name
            EnsureVariableExists(Type, MethodName, false);

            // Parameter variables
            foreach (string local in LocalVariables)
            {
                string[] parts = local.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length < 2)
                    throw new CommandException("Invalid method parameter");

                string variableType = parts[0].Trim();
                string variableName = parts[1].Trim();

                EnsureVariableExists(variableType, variableName, true);
            }
        }

        /// <summary>
        /// Ensures that a variable of the specified type exists in the program.
        /// </summary>
        /// <param name="type">
        /// The variable type (<c>int</c> or <c>real</c>).
        /// </param>
        /// <param name="name">
        /// The variable name.
        /// </param>
        /// <param name="isLocal">
        /// Indicates whether the variable is local to the method.
        /// </param>
        /// <exception cref="CommandException">
        /// Thrown when an unsupported variable type is encountered.
        /// </exception>
        private void EnsureVariableExists(string type, string name, bool isLocal)
        {
            if (Program.VariableExists(name))
                return;

            switch (type.ToLower())
            {
                case "int":
                    AppInt intVar = new AppInt
                    {
                        VarName = name,
                        Local = isLocal
                    };
                    Program.AddVariable(intVar);
                    break;

                case "real":
                    AppReal realVar = new AppReal
                    {
                        VarName = name,
                        Local = isLocal
                    };
                    Program.AddVariable(realVar);
                    break;

                default:
                    throw new CommandException("Unsupported method variable type: " + type);
            }
        }

        /// <summary>
        /// Parses the method signature from the parameter list.
        /// </summary>
        /// <param name="parameterList">
        /// The raw parameter string containing the return type,
        /// method name, and parameter list.
        /// </param>
        /// <remarks>
        /// Expected syntax:
        /// <c>method int area int width, int height</c>
        /// </remarks>
        /// <exception cref="CommandException">
        /// Thrown when the method declaration format is invalid.
        /// </exception>
        private void ParseMethodSignature(string parameterList)
        {
            string[] parts = parameterList.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 3)
                throw new CommandException("Invalid method declaration");

            Type = parts[0].Trim();
            MethodName = parts[1].Trim();

            List<string> locals = new();

            string parametersText = string.Join(" ", parts, 2, parts.Length - 2);
            string[] parameters = parametersText.Split(',');

            foreach (string parameter in parameters)
            {
                string[] paramParts = parameter.Trim()
                    .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                if (paramParts.Length < 2)
                    throw new CommandException("Invalid method parameter");

                locals.Add(paramParts[0] + " " + paramParts[1]);
            }

            LocalVariables = locals.ToArray();
        }
    }
}