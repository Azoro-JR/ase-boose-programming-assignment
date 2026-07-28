using BOOSE;

namespace BOOSEIde
{
    /// <summary>
    /// Represents a custom implementation of the BOOSE <c>circle</c> command
    /// with restrictions removed.
    /// </summary>
    /// <remarks>
    /// This class replaces the original BOOSE <c>Circle</c> command and removes
    /// the radius limitation imposed by the standard implementation.
    /// It allows circles of any size while still maintaining basic canvas safety checks.
    /// </remarks>
    public class AppCircle : CommandOneParameter
    {
        /// <summary>
        /// Stores the radius of the circle to be drawn.
        /// </summary>
        private int radius;

        /// <summary>
        /// Initializes a new instance of the <see cref="AppCircle"/> class.
        /// </summary>
        public AppCircle()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AppCircle"/> class
        /// with a canvas and radius value.
        /// </summary>
        /// <param name="canvas">
        /// The canvas used for drawing operations.
        /// </param>
        /// <param name="radius">
        /// The radius of the circle to draw.
        /// </param>
        public AppCircle(Canvas canvas, int radius)
            : base(canvas)
        {
            this.radius = radius;
        }

        /// <summary>
        /// Executes the circle drawing command.
        /// </summary>
        /// <remarks>
        /// The radius value is retrieved from the evaluated parameters and
        /// used to draw a circle on the canvas.
        /// 
        /// Unlike the original BOOSE implementation, this version removes
        /// the maximum radius restriction and allows larger circles.
        /// </remarks>
        /// <exception cref="CanvasException">
        /// Thrown when the radius is less than 1.
        /// </exception>
        public override void Execute()
        {
            base.Execute();

            // Read radius from evaluated int parameters
            radius = base.Paramsint[0];

            // Keep canvas safety validation
            if (radius < 1)
                throw new CanvasException("Circle radius must be at least 1.");

            // Restriction removed: no upper radius limit
            base.Canvas.Circle(radius, filled: false);
        }

        /// <summary>
        /// Validates the parameters provided for the circle command.
        /// </summary>
        /// <param name="parameterList">
        /// The parameters supplied to the command.
        /// </param>
        /// <exception cref="CommandException">
        /// Thrown when the number of parameters is invalid.
        /// </exception>
        public override void CheckParameters(string[] parameterList)
        {
            if (parameterList.Length != 1)
            {
                throw new CommandException(
                    $"Invalid number of parameters for {ToString()}. Expected: circle &lt;radius&gt;");
            }
        }
    }
}