using BOOSE;
using System.Text.RegularExpressions;

namespace BOOSEIde
{
    /// <summary>
    /// Adapter class that wraps the BOOSE <see cref="Parser"/> and extends its behaviour.
    /// </summary>
    /// <remarks>
    /// This class implements the Adapter design pattern by adapting the BOOSE Parser
    /// to support additional features such as:
    /// - Operator normalization
    /// - Variable reassignment handling
    /// - Improved error reporting
    /// </remarks>
    public class AppParser : IParser
    {
        /// <summary>
        /// The underlying BOOSE parser (Adaptee).
        /// </summary>
        private Parser baseParser;

        /// <summary>
        /// Factory used to create BOOSE command objects.
        /// </summary>
        private CommandFactory commandFactory;

        /// <summary>
        /// Stored program instance used to manage variables and compiled commands.
        /// </summary>
        private AppStoredProgram storedProgram;

        /// <summary>
        /// Initializes a new instance of the <see cref="AppParser"/> adapter.
        /// </summary>
        /// <param name="commandFactory">Command factory.</param>
        /// <param name="storedProgram">Stored program.</param>
        public AppParser(CommandFactory commandFactory, AppStoredProgram storedProgram)
        {
            this.commandFactory = commandFactory;
            this.storedProgram = storedProgram;

            // 🔥 Adaptee (original BOOSE parser)
            this.baseParser = new Parser(commandFactory, storedProgram);
        }

        /// <summary>
        /// Parses a single line of BOOSE code with extended functionality.
        /// </summary>
        /// <param name="line">The line of code.</param>
        /// <returns>The parsed command or null.</returns>
        public ICommand? ParseCommand(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
                return null;

            line = line.Trim();

            if (line.StartsWith("*"))
                return null;

            // 🔥 Custom preprocessing (Adapter responsibility)
            line = NormalizeOperators(line);

            string[] elements = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string commandType = elements[0];
            string parameters = line[commandType.Length..].Trim();

            // 🔥 Handle variable reassignment
            if (elements.Length >= 2 && elements[1] == "=")
            {
                parameters = $"{commandType} {parameters.Trim()}";

                Evaluation variable = storedProgram.GetVariable(commandType);

                switch (variable)
                {
                    case AppInt:
                        commandType = "int";
                        break;

                    case AppReal:
                        commandType = "real";
                        break;

                    default:
                        throw new ParserException("Invalid variable type");
                }

                // 🔥 Rebuild line for BOOSE parser
                line = $"{commandType} {parameters}";
            }

            try
            {
                // 🔥 Delegate to BOOSE parser (Adaptee)
                return baseParser.ParseCommand(line);
            }
            catch (BOOSEException ex)
            {
                throw new ParserException(ex.Message);
            }
        }

        /// <summary>
        /// Parses an entire BOOSE program line by line.
        /// </summary>
        /// <param name="programText">Full program text.</param>
        public void ParseProgram(string programText)
        {
            programText += "\nint endofprogram = 0";

            string[] lines = programText.Split('\n');

            for (int lineNo = 1; lineNo <= lines.Length; lineNo++)
            {
                string line = lines[lineNo - 1].Trim();

                if (string.IsNullOrWhiteSpace(line))
                    continue;

                try
                {
                    ParseCommand(line);
                }
                catch (BOOSEException ex)
                {
                    throw new ParserException($"{ex.Message} at line {lineNo}.");
                }
            }
        }

        /// <summary>
        /// Normalizes arithmetic operators for consistent parsing.
        /// </summary>
        /// <param name="line">Input line.</param>
        /// <returns>Normalized line.</returns>
        private string NormalizeOperators(string line)
        {
            line = line.Replace("+", " + ");
            line = line.Replace("*", " * ");
            line = line.Replace("/", " / ");

            // Avoid breaking negative numbers
            line = Regex.Replace(line, @"(?<=\S)-", " - ");

            return line;
        }
    }
}