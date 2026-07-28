using BOOSE;
using System.Drawing;

namespace BOOSEIde
{
    /// <summary>
    /// Provides a concrete implementation of the BOOSE <see cref="ICanvas"/> interface.
    /// This class manages drawing operations such as lines, shapes, text, and colour
    /// on a bitmap-based canvas used by the BOOSE IDE.
    /// </summary>
    /// <remarks>
    /// This version implements the Singleton design pattern to ensure that only
    /// one canvas instance exists throughout the application lifecycle.
    /// </remarks>
    public class AppCanvas : ICanvas
    {
        /// <summary>
        /// Holds the single shared instance of the <see cref="AppCanvas"/> class.
        /// </summary>
        private static AppCanvas? instance;

        /// <summary>
        /// Bitmap used as the drawing surface.
        /// </summary>
        private Bitmap canvasBitmap;

        /// <summary>
        /// Graphics object used to render shapes and text on the canvas.
        /// </summary>
        private Graphics g;

        /// <summary>
        /// Current X coordinate of the drawing cursor.
        /// </summary>
        private int xPos;

        /// <summary>
        /// Current Y coordinate of the drawing cursor.
        /// </summary>
        private int yPos;

        /// <summary>
        /// Pen used for drawing shapes and lines.
        /// </summary>
        private Pen pen;

        /// <summary>
        /// Initializes a new instance of the <see cref="AppCanvas"/> class
        /// with the specified canvas size.
        /// </summary>
        /// <param name="xsize">Width of the canvas.</param>
        /// <param name="ysize">Height of the canvas.</param>
        /// <remarks>
        /// The constructor is private to prevent direct instantiation and enforce
        /// Singleton usage through <see cref="GetInstance(int, int)"/>.
        /// </remarks>
        private AppCanvas(int xsize, int ysize)
        {
            canvasBitmap = new Bitmap(xsize, ysize);
            g = Graphics.FromImage(canvasBitmap);
            g.Clear(Color.White);

            Xpos = 0;
            Ypos = 0;
            pen = new Pen(Color.Black);
        }

        /// <summary>
        /// Returns the single shared instance of the <see cref="AppCanvas"/> class.
        /// If no instance exists, a new one is created using the specified size.
        /// </summary>
        /// <param name="xsize">Width of the canvas.</param>
        /// <param name="ysize">Height of the canvas.</param>
        /// <returns>
        /// The single shared <see cref="AppCanvas"/> instance.
        /// </returns>
        public static AppCanvas GetInstance(int xsize, int ysize)
        {
            if (instance == null)
            {
                instance = new AppCanvas(xsize, ysize);
            }

            return instance;
        }

        /// <summary>
        /// Gets the current X position of the drawing cursor.
        /// </summary>
        public int Xpos
        {
            get => xPos;
            set => xPos = value;
        }

        /// <summary>
        /// Gets the current Y position of the drawing cursor.
        /// </summary>
        public int Ypos
        {
            get => yPos;
            set => yPos = value;
        }

        /// <summary>
        /// Gets or sets the current pen colour used for drawing operations.
        /// </summary>
        public object PenColour
        {
            get => pen.Color;
            set
            {
                if (value is Color color)
                {
                    pen.Color = color;
                }
            }
        }

        /// <summary>
        /// Draws a circle at the current cursor position.
        /// </summary>
        /// <param name="radius">Radius of the circle.</param>
        /// <param name="filled">Indicates whether the circle should be filled.</param>
        public void Circle(int radius, bool filled)
        {
            int diameter = radius * 2;
            int left = Xpos - radius;
            int top = Ypos - radius;

            if (filled)
            {
                using (SolidBrush brush = new SolidBrush(pen.Color))
                {
                    g.FillEllipse(brush, left, top, diameter, diameter);
                }
            }
            else
            {
                g.DrawEllipse(pen, left, top, diameter, diameter);
            }
        }

        /// <summary>
        /// Clears the canvas by filling it with a white background.
        /// </summary>
        public void Clear()
        {
            g.Clear(Color.White);
        }

        /// <summary>
        /// Draws a line from the current cursor position to the specified coordinates.
        /// The cursor is then moved to the new position.
        /// </summary>
        /// <param name="x">Destination X coordinate.</param>
        /// <param name="y">Destination Y coordinate.</param>
        public void DrawTo(int x, int y)
        {
            g.DrawLine(pen, Xpos, Ypos, x, y);
            Xpos = x;
            Ypos = y;
        }

        /// <summary>
        /// Retrieves the bitmap representing the current canvas.
        /// </summary>
        /// <returns>
        /// The bitmap object containing the current drawing surface.
        /// </returns>
        public object getBitmap()
        {
            return canvasBitmap;
        }

        /// <summary>
        /// Moves the drawing cursor to the specified coordinates
        /// without drawing anything.
        /// </summary>
        /// <param name="x">New X coordinate.</param>
        /// <param name="y">New Y coordinate.</param>
        public void MoveTo(int x, int y)
        {
            Xpos = x;
            Ypos = y;
        }

        /// <summary>
        /// Draws a rectangle from the current cursor position.
        /// </summary>
        /// <param name="width">Width of the rectangle.</param>
        /// <param name="height">Height of the rectangle.</param>
        /// <param name="filled">Indicates whether the rectangle should be filled.</param>
        public void Rect(int width, int height, bool filled)
        {
            if (filled)
            {
                using (SolidBrush brush = new SolidBrush(pen.Color))
                {
                    g.FillRectangle(brush, Xpos, Ypos, width, height);
                }
            }
            else
            {
                g.DrawRectangle(pen, Xpos, Ypos, width, height);
            }
        }

        /// <summary>
        /// Resets the cursor position to the origin (0,0).
        /// </summary>
        public void Reset()
        {
            Xpos = 0;
            Ypos = 0;
        }

        /// <summary>
        /// Resizes the canvas and creates a new bitmap drawing surface.
        /// </summary>
        /// <param name="width">New canvas width.</param>
        /// <param name="height">New canvas height.</param>
        public void Set(int width, int height)
        {
            canvasBitmap = new Bitmap(width, height);
            g = Graphics.FromImage(canvasBitmap);
            g.Clear(Color.White);
        }

        /// <summary>
        /// Sets the current drawing colour using RGB values.
        /// </summary>
        /// <param name="red">Red colour component (0 to 255).</param>
        /// <param name="green">Green colour component (0 to 255).</param>
        /// <param name="blue">Blue colour component (0 to 255).</param>
        public void SetColour(int red, int green, int blue)
        {
            pen.Color = Color.FromArgb(red, green, blue);
        }

        /// <summary>
        /// Draws a triangle with its base starting at the current cursor position.
        /// </summary>
        /// <param name="width">Width of the triangle base.</param>
        /// <param name="height">Height of the triangle.</param>
        public void Tri(int width, int height)
        {
            Point p1 = new Point(Xpos, Ypos);
            Point p2 = new Point(Xpos + width, Ypos);
            Point p3 = new Point(Xpos + (width / 2), Ypos - height);

            g.DrawPolygon(pen, new Point[] { p1, p2, p3 });
        }

        /// <summary>
        /// Writes text onto the canvas at the current cursor position.
        /// </summary>
        /// <param name="text">Text string to draw.</param>
        public void WriteText(string text)
        {
            using (Font font = new Font("Arial", 12))
            using (SolidBrush brush = new SolidBrush(pen.Color))
            {
                g.DrawString(text, font, brush, Xpos, Ypos);
            }

            Ypos += 20;
        }
    }
}