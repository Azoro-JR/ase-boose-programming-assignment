using BOOSE;
using System.Linq;

namespace BOOSEIde
{
    /// <summary>
    /// Represents a compound command within the BOOSE IDE.
    /// </summary>
    /// <remarks>
    /// Compound commands define structured program blocks such as
    /// <c>if</c>, <c>while</c>, <c>for</c>, and <c>method</c>.
    /// These commands require a matching terminating command
    /// (for example <c>end if</c> or <c>end while</c>) and
    /// maintain a reference to their corresponding command.
    /// </remarks>
    public class AppCompoundCommand : AppConditionalCommand
    {
        /// <summary>
        /// Gets or sets the corresponding compound command that
        /// completes the current block.
        /// </summary>
        /// <remarks>
        /// For example, an <c>if</c> command will be paired with
        /// an <c>end if</c> command.
        /// </remarks>
        public AppConditionalCommand? CorrespondingCommand { get; set; }

        /// <summary>
        /// Validates the parameters supplied to the compound command.
        /// </summary>
        /// <param name="parameter">
        /// The parameter list supplied to the command.
        /// </param>
        /// <exception cref="CommandException">
        /// Thrown when the parameter count is invalid or when
        /// the command type is not recognized.
        /// </exception>
        public override void CheckParameters(string[] parameter)
        {
            if (parameter == null || parameter.Length != 1)
            {
                throw new CommandException("Compound command requires one parameter");
            }

            string text = parameter[0].ToLower();

            if (!text.Contains("if") &&
                !text.Contains("while") &&
                !text.Contains("for") &&
                !text.Contains("method"))
            {
                throw new CommandException("Invalid compound command parameter");
            }
        }

        /// <summary>
        /// Reduces or removes restrictions imposed by the base BOOSE implementation.
        /// </summary>
        /// <remarks>
        /// This method exists to allow derived classes to override
        /// or bypass limitations present in the original BOOSE command structure.
        /// Currently, the method intentionally performs no operations.
        /// </remarks>
        protected void ReduceRestrictions()
        {
            // intentionally empty
        }

        /// <summary>
        /// Compiles the compound command.
        /// </summary>
        /// <remarks>
        /// The base compilation logic from <see cref="AppConditionalCommand"/>
        /// is used without modification.
        /// </remarks>
        public override void Compile()
        {
            base.Compile();
        }
    }
}