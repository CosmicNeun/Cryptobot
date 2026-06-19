namespace tpopovska
{
    partial class Form1
    {
        private System.ComponentModel.IContainer komponente = null;

        protected override void Dispose(bool odbacivanje)
        {
            if (odbacivanje && (komponente != null))
            {
                komponente.Dispose();
            }
            base.Dispose(odbacivanje);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
        }

        #endregion
    }
}