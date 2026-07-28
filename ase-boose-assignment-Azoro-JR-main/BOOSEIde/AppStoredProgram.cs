using BOOSE;
using System.Collections.Generic;
using System.Globalization;

namespace BOOSEIde
{
    /// <summary>
    /// Represents a customized stored program implementation for the BOOSE IDE.
    /// </summary>
    /// <remarks>
    /// This class extends the BOOSE <see cref="StoredProgram"/> to support
    /// advanced features such as conditional command tracking, user-defined
    /// methods, and enhanced handling of real number variables.
    /// </remarks>
    public class AppStoredProgram : StoredProgram
    {
        /// <summary>
        /// Stack used to track active conditional commands such as
        /// <c>if</c>, <c>while</c>, <c>for</c>, and <c>method</c>.
        /// </summary>
        private Stack<AppConditionalCommand> conditionalStack = new Stack<AppConditionalCommand>();

        /// <summary>
        /// Dictionary containing all user-defined methods indexed by name.
        /// </summary>
        private Dictionary<string, AppMethod> methods = new Dictionary<string, AppMethod>();

        /// <summary>
        /// Stores the currently active method call.
        /// </summary>
        private AppMethod? activeMethodCall;

        /// <summary>
        /// Initializes a new instance of the <see cref="AppStoredProgram"/> class.
        /// </summary>
        /// <param name="canvas">
        /// The canvas used for drawing commands during program execution.
        /// </param>
        public AppStoredProgram(ICanvas canvas) : base(canvas)
        {
        }

        /// <summary>
        /// Gets or sets the currently active method call.
        /// </summary>
        /// <remarks>
        /// This property is used during method execution to track
        /// which method invocation is currently active.
        /// </remarks>
        public AppMethod? ActiveMethodCall
        {
            get => activeMethodCall;
            set => activeMethodCall = value;
        }

        /// <summary>
        /// Pushes a conditional command onto the conditional stack.
        /// </summary>
        /// <param name="command">
        /// The conditional command being compiled or executed.
        /// </param>
        /// <remarks>
        /// This method is used during compilation to match compound
        /// commands such as <c>if</c>, <c>while</c>, <c>for</c>, and
        /// <c>method</c> with their corresponding <c>end</c> commands.
        /// </remarks>
        public void PushConditionalCommand(AppConditionalCommand command)
        {
            conditionalStack.Push(command);
        }

        /// <summary>
        /// Pops the most recent conditional command from the stack.
        /// </summary>
        /// <returns>
        /// The most recently pushed <see cref="AppConditionalCommand"/>.
        /// </returns>
        /// <exception cref="CommandException">
        /// Thrown when no matching conditional command exists.
        /// </exception>
        public AppConditionalCommand PopConditional()
        {
            if (conditionalStack.Count == 0)
                throw new CommandException("No matching conditional command found");

            return conditionalStack.Pop();
        }

        /// <summary>
        /// Registers a user-defined method in the stored program.
        /// </summary>
        /// <param name="method">
        /// The method definition to register.
        /// </param>
        /// <remarks>
        /// Methods are stored using a case-insensitive key to allow
        /// flexible method name lookup during execution.
        /// </remarks>
        public void AddAppMethod(AppMethod method)
        {
            methods[method.MethodName.ToLower()] = method;
        }

        /// <summary>
        /// Retrieves a registered method by name.
        /// </summary>
        /// <param name="methodName">
        /// The name of the method to retrieve.
        /// </param>
        /// <returns>
        /// The matching <see cref="AppMethod"/> instance.
        /// </returns>
        /// <exception cref="CommandException">
        /// Thrown when the requested method cannot be found.
        /// </exception>
        public AppMethod GetAppMethod(string methodName)
        {
            if (methods.TryGetValue(methodName.ToLower(), out AppMethod method))
                return method;

            throw new CommandException("Method not found: " + methodName);
        }

        /// <summary>
        /// Updates the value of a variable in the stored program.
        /// </summary>
        /// <param name="varName">
        /// The name of the variable to update.
        /// </param>
        /// <param name="value">
        /// The new value to assign.
        /// </param>
        /// <remarks>
        /// If the variable is an <see cref="AppReal"/>, the real value
        /// is updated directly. Otherwise, the base BOOSE implementation
        /// handles the update.
        /// </remarks>
        public override void UpdateVariable(string varName, double value)
        {
            Evaluation variable = GetVariable(varName);

            if (variable is AppReal realVar)
            {
                realVar.RealValue = value;
                return;
            }

            base.UpdateVariable(varName, value);
        }

        /// <summary>
        /// Retrieves the value of a variable as a string.
        /// </summary>
        /// <param name="varName">
        /// The variable name.
        /// </param>
        /// <returns>
        /// The variable value as a string.
        /// </returns>
        /// <remarks>
        /// Real variables are formatted using invariant culture to
        /// ensure consistent decimal formatting.
        /// </remarks>
        public override string GetVarValue(string varName)
        {
            Evaluation variable = GetVariable(varName);

            if (variable is AppReal realVar)
                return realVar.RealValue.ToString(CultureInfo.InvariantCulture);

            return base.GetVarValue(varName);
        }
    }
}