using BOOSE;

namespace BOOSEIde
{
    /// <summary>
    /// Custom command factory used by the BOOSE IDE.
    /// </summary>
    /// <remarks>
    /// This factory overrides the default BOOSE <see cref="CommandFactory"/>
    /// to create extended command implementations that remove restrictions
    /// or add new language features such as methods, arrays, and real numbers.
    /// </remarks>
    public class AppCommandFactory : CommandFactory
    {
        /// <summary>
        /// Canvas instance used by commands that require drawing operations.
        /// </summary>
        private readonly AppCanvas canvas;

        /// <summary>
        /// Initializes a new instance of the <see cref="AppCommandFactory"/> class.
        /// </summary>
        /// <param name="canvas">
        /// The canvas used by drawing-related commands.
        /// </param>
        public AppCommandFactory(AppCanvas canvas)
        {
            this.canvas = canvas;
        }

        /// <summary>
        /// Creates a command instance based on the specified command type.
        /// </summary>
        /// <param name="commandType">
        /// The command keyword entered in the BOOSE program.
        /// </param>
        /// <returns>
        /// An <see cref="ICommand"/> instance corresponding to the command type.
        /// If the command is not recognized by this factory, the base
        /// <see cref="CommandFactory.MakeCommand(string)"/> implementation is used.
        /// </returns>
        /// <remarks>
        /// This method maps BOOSE language keywords to their custom implementations
        /// in the IDE. These implementations often remove restrictions found in
        /// the standard BOOSE library.
        /// </remarks>
        public override ICommand MakeCommand(string commandType)
        {
            string cmd = commandType.ToLower().Trim();

            if (cmd == "moveto")
                return new AppMoveTo();
            else if (cmd == "int")
                return new AppInt();
            else if (cmd == "real")
                return new AppReal();
            else if (cmd == "write")
                return new AppWrite(canvas);
            else if (cmd == "array")
                return new AppArray();
            else if (cmd == "rect")
                return new AppRect();
            else if (cmd == "if")
                return new AppIf();
            else if (cmd == "else")
                return new AppElse();
            else if (cmd == "end")
                return new AppEnd();
            else if (cmd == "circle")
                return new AppCircle();
            else if (cmd == "for")
                return new AppFor();
            else if (cmd == "while")
                return new AppWhile();
            else if (cmd == "poke")
                return new AppPoke();
            else if (cmd == "peek")
                return new AppPeek();
            else if (cmd == "method")
                return new AppMethod();
            else if (cmd == "call")
                return new AppCall();

            return base.MakeCommand(commandType);
        }
    }
}