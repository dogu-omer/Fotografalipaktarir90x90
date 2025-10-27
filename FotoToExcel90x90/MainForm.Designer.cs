using System.Windows.Forms;

namespace FotoToExcel90x90
{
    partial class MainForm
    {
        private Button btnSelectFolder;
        private TextBox txtFolder;
        private Button btnRun;
        private Label lblInfo;
        private NumericUpDown nudSize;

        private void InitializeComponent()
        {
            this.btnSelectFolder = new Button();
            this.txtFolder = new TextBox();
            this.btnRun = new Button();
            this.lblInfo = new Label();
            this.nudSize = new NumericUpDown();

            ((System.ComponentModel.ISupportInitialize)(this.nudSize)).BeginInit();
            this.SuspendLayout();

            // btnSelectFolder
            this.btnSelectFolder.Location = new System.Drawing.Point(24, 24);
            this.btnSelectFolder.Name = "btnSelectFolder";
            this.btnSelectFolder.Size = new System.Drawing.Size(140, 32);
            this.btnSelectFolder.TabIndex = 0;
            this.btnSelectFolder.Text = "Klasör Seç";
            this.btnSelectFolder.UseVisualStyleBackColor = true;
            this.btnSelectFolder.Click += new System.EventHandler(this.btnSelectFolder_Click);

            // txtFolder
            this.txtFolder.Location = new System.Drawing.Point(180, 27);
            this.txtFolder.Name = "txtFolder";
            this.txtFolder.Size = new System.Drawing.Size(520, 23);
            this.txtFolder.TabIndex = 1;

            // nudSize
            this.nudSize.Location = new System.Drawing.Point(24, 72);
            this.nudSize.Minimum = 40;
            this.nudSize.Maximum = 600;
            this.nudSize.Value = 90;
            this.nudSize.Name = "nudSize";
            this.nudSize.Size = new System.Drawing.Size(140, 23);
            this.nudSize.TabIndex = 2;

            // btnRun
            this.btnRun.Location = new System.Drawing.Point(180, 68);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new System.Drawing.Size(220, 32);
            this.btnRun.TabIndex = 3;
            this.btnRun.Text = "Excel’e Aktar (B4 → aşağı)";
            this.btnRun.UseVisualStyleBackColor = true;
            this.btnRun.Click += new System.EventHandler(this.btnRun_Click);

            // lblInfo
            this.lblInfo.Location = new System.Drawing.Point(24, 112);
            this.lblInfo.Size = new System.Drawing.Size(676, 60);
            this.lblInfo.TabIndex = 4;
            this.lblInfo.Text = "Seçilen klasördeki fotoğraflar B4 hücresinden aşağı tek sütunda yerleştirilecek.\r\nBoyut: 90 (değiştirilebilir). Çıktı: FotografRaporu.xlsx";

            // MainForm
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(720, 200);
            this.Controls.Add(this.btnSelectFolder);
            this.Controls.Add(this.txtFolder);
            this.Controls.Add(this.nudSize);
            this.Controls.Add(this.btnRun);
            this.Controls.Add(this.lblInfo);
            this.Name = "MainForm";
            this.Text = "Foto → Excel (B4’ten aşağı, NPOI)";

            ((System.ComponentModel.ISupportInitialize)(this.nudSize)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
