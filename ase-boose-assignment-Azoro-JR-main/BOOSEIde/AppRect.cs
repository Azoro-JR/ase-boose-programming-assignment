using BOOSE;

namespace BOOSEIde
{
    /// <summary>
    /// Represents a custom rectangle drawing command in the BOOSE IDE.
    /// </summary>
    /// <remarks>
    /// This class extends the BOOSE <see cref="Rect"/> command and removes
    /// the size restriction imposed by the original BOOSE implementation.
    /// If the base command throws a <see cref="RestrictionException"/>,
    /// it is caught and ignored so that rectangles of any size can be drawn.
    /// </remarks>
    public class AppRect : Rect
    {
        /// <summary>
        /// Executes the rectangle drawing command.
        /// </summary>
        /// <remarks>
        /// The base implementation is first executed so that parameter
        /// evaluation occurs. If the BOOSE restriction is triggered,
        /// it is ignored and the rectangle is drawn manually using
        /// the evaluated width and height values.
        /// </remarks>
        /// <exception cref="CanvasException">
        /// May be thrown if the canvas encounters an error during drawing.
        /// </exception>
        public override void Execute()
        {
            try
            {
                // Let BOOSE evaluate parameters
                base.Execute();
            }
            catch (RestrictionException)
            {
                // Ignore the size restriction
            }

            // At this point Paramsint[] has already been set
            int width = Paramsint[0];
            int height = Paramsint[1];

            // Draw rectangle without restriction
            Canvas.Rect(width, height, false);
        }
    }
}