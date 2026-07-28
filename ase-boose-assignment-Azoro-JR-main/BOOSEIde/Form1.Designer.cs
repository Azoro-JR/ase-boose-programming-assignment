namespace BOOSEIde
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            txtCode = new TextBox();
            btnRun = new Button();
            pnlCanvas = new Panel();
            SuspendLayout();
            // 
            // txtCode
            // 
            txtCode.Font = new Font("Consolas", 10F);
            txtCode.Location = new Point(20, 20);
            txtCode.Multiline = true;
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(328, 350);
            txtCode.TabIndex = 0;
            txtCode.TextChanged += txtCode_TextChanged;
            // 
            // btnRun
            // 
            btnRun.Location = new Point(20, 380);
            btnRun.Name = "btnRun";
            btnRun.Size = new Size(250, 35);
            btnRun.TabIndex = 1;
            btnRun.Text = "Run";
            btnRun.UseVisualStyleBackColor = true;
            btnRun.Click += btnRun_Click;
            // 
            // pnlCanvas
            // 
            pnlCanvas.BackColor = SystemColors.Window;
            pnlCanvas.Location = new Point(382, 20);
            pnlCanvas.Name = "pnlCanvas";
            pnlCanvas.Size = new Size(506, 350);
            pnlCanvas.TabIndex = 2;
            pnlCanvas.Paint += pnlCanvas_Paint;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(953, 450);
            Controls.Add(pnlCanvas);
            Controls.Add(btnRun);
            Controls.Add(txtCode);
            Name = "Form1";
            Text = "BOOSE IDE";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCode;
        private Button btnRun;
        private Panel pnlCanvas;
    }
}