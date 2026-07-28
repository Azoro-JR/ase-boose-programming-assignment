using BOOSE;

namespace BOOSEIde
{
    /// <summary>
    /// Represents a custom implementation of the BOOSE <c>moveto</c> command.
    /// </summary>
    /// <remarks>
    /// This class overrides the default BOOSE <see cref="CommandTwoParameters"/>
    /// implementation to remove the coordinate restriction normally imposed
    /// by the BOOSE library. It allows the drawing cursor to move to any
    /// integer coordinate on the canvas.
    /// </remarks>
    public class AppMoveTo : CommandTwoParameters
    {
        /// <summary>
        /// Executes the <c>moveto</c> command and updates the canvas cursor position.
        /// </summary>
        /// <remarks>
        /// The command expects two integer parameters representing the
        /// destination X and Y coordinates. Unlike the standard BOOSE
        /// implementation, this version removes the typical coordinate
        /// limitation (e.g., maximum of 150).
        /// </remarks>
        /// <exception cref="CanvasException">
        /// Thrown when non-integer values are provided for the coordinates.
        /// </exception>
        public override void Execute()
        {
            base.Execute();

            if (IsDouble)
            {
                throw new CanvasException("MoveTo only accepts integer values.");
            }

            // Restriction removed: original BOOSE implementation limited coordinates
            base.Canvas.MoveTo(base.Paramsint[0], base.Paramsint[1]);
        }
    }
}