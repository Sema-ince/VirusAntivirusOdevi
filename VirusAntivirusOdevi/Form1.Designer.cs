namespace VirusAntivirusOdevi
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnVirusYap = new System.Windows.Forms.Button();
            this.btnTara = new System.Windows.Forms.Button();
            this.lstLog = new System.Windows.Forms.ListBox();
            this.prgSurec = new System.Windows.Forms.ProgressBar();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnVirusYap
            // 
            this.btnVirusYap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnVirusYap.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnVirusYap.FlatAppearance.BorderSize = 0;
            this.btnVirusYap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVirusYap.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnVirusYap.ForeColor = System.Drawing.Color.White;
            this.btnVirusYap.Location = new System.Drawing.Point(48, 133);
            this.btnVirusYap.Name = "btnVirusYap";
            this.btnVirusYap.Size = new System.Drawing.Size(286, 60);
            this.btnVirusYap.TabIndex = 0;
            this.btnVirusYap.Text = "VİRÜS BULAŞTIR";
            this.btnVirusYap.UseVisualStyleBackColor = false;
            this.btnVirusYap.Click += new System.EventHandler(this.btnVirusYap_Click);
            // 
            // btnTara
            // 
            this.btnTara.BackColor = System.Drawing.Color.Green;
            this.btnTara.FlatAppearance.BorderColor = System.Drawing.Color.Green;
            this.btnTara.FlatAppearance.BorderSize = 0;
            this.btnTara.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTara.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTara.ForeColor = System.Drawing.Color.White;
            this.btnTara.Location = new System.Drawing.Point(48, 236);
            this.btnTara.Name = "btnTara";
            this.btnTara.Size = new System.Drawing.Size(286, 60);
            this.btnTara.TabIndex = 1;
            this.btnTara.Text = "SİSTEMİ TARA VE TEMİZLE";
            this.btnTara.UseVisualStyleBackColor = false;
            this.btnTara.Click += new System.EventHandler(this.btnTara_Click);
            // 
            // lstLog
            // 
            this.lstLog.BackColor = System.Drawing.Color.LightGray;
            this.lstLog.FormattingEnabled = true;
            this.lstLog.ItemHeight = 16;
            this.lstLog.Location = new System.Drawing.Point(504, 59);
            this.lstLog.Name = "lstLog";
            this.lstLog.Size = new System.Drawing.Size(249, 324);
            this.lstLog.TabIndex = 2;
            // 
            // prgSurec
            // 
            this.prgSurec.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.prgSurec.Location = new System.Drawing.Point(48, 402);
            this.prgSurec.Name = "prgSurec";
            this.prgSurec.Size = new System.Drawing.Size(705, 36);
            this.prgSurec.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(501, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(130, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "Tarama Sonuçları";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.prgSurec);
            this.Controls.Add(this.lstLog);
            this.Controls.Add(this.btnTara);
            this.Controls.Add(this.btnVirusYap);
            this.Name = "Form1";
            this.Text = "Antivirüsv1.0";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnVirusYap;
        private System.Windows.Forms.Button btnTara;
        private System.Windows.Forms.ListBox lstLog;
        private System.Windows.Forms.ProgressBar prgSurec;
        private System.Windows.Forms.Label label1;
    }
}

