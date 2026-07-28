using BOOSE;

namespace BOOSEIde
{
    public partial class Form1 : Form
    {
        private AppCanvas canvas;
        private bool isAboutShown = true; // 🔥 Track About visibility

        public Form1()
        {
            InitializeComponent();
            canvas = new AppCanvas(pnlCanvas.Width, pnlCanvas.Height);

            // 🔥 Hook events
            this.Load += Form1_Load;
            txtCode.Click += txtCode_Click;
        }

        // ✅ Show AboutBOOSE text on load
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                txtCode.Text = AboutBOOSE.about();
            }
            catch
            {
                txtCode.Text = "BOOSE IDE Loaded";
            }
        }

        // ✅ Clear About text when textbox is clicked
        private void txtCode_Click(object sender, EventArgs e)
        {
            if (isAboutShown)
            {
                txtCode.Clear();
                isAboutShown = false;
            }
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            try
            {
                // Clear previous drawing
                canvas.Clear();

                // ✅ Create fresh BOOSE pipeline every run
                CommandFactory factory = new AppCommandFactory(canvas);
                AppStoredProgram program = new AppStoredProgram(canvas);
                IParser parser = new AppParser(factory, program);

                string code = txtCode.Text;

                parser.ParseProgram(code);
                program.Run();

                pnlCanvas.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void pnlCanvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Bitmap b = (Bitmap)canvas.getBitmap();
            g.DrawImage(b, 0, 0);
        }

        private void txtCode_TextChanged(object sender, EventArgs e) { }
    }
}