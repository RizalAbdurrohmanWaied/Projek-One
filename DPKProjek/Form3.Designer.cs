namespace DPKProjek
{
    partial class Form3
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
            this.labelFromKalkulatroSederhana = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtBilangan1 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtBilangan2 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtHasil = new System.Windows.Forms.TextBox();
            this.btnTambah = new System.Windows.Forms.Button();
            this.btnKurang = new System.Windows.Forms.Button();
            this.btnKali = new System.Windows.Forms.Button();
            this.btnBagi = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelFromKalkulatroSederhana
            // 
            this.labelFromKalkulatroSederhana.AutoSize = true;
            this.labelFromKalkulatroSederhana.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelFromKalkulatroSederhana.Location = new System.Drawing.Point(233, 50);
            this.labelFromKalkulatroSederhana.Name = "labelFromKalkulatroSederhana";
            this.labelFromKalkulatroSederhana.Size = new System.Drawing.Size(309, 32);
            this.labelFromKalkulatroSederhana.TabIndex = 2;
            this.labelFromKalkulatroSederhana.Text = "Kalkulator Sederhana";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(197, 137);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "Bilangan Ke-1 ";
            // 
            // txtBilangan1
            // 
            this.txtBilangan1.Location = new System.Drawing.Point(200, 157);
            this.txtBilangan1.Name = "txtBilangan1";
            this.txtBilangan1.Size = new System.Drawing.Size(100, 22);
            this.txtBilangan1.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(200, 209);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "Bilangan Ke-2";
            // 
            // txtBilangan2
            // 
            this.txtBilangan2.Location = new System.Drawing.Point(203, 229);
            this.txtBilangan2.Name = "txtBilangan2";
            this.txtBilangan2.Size = new System.Drawing.Size(100, 22);
            this.txtBilangan2.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(200, 270);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(38, 16);
            this.label3.TabIndex = 7;
            this.label3.Text = "Hasil";
            // 
            // txtHasil
            // 
            this.txtHasil.Location = new System.Drawing.Point(203, 290);
            this.txtHasil.Name = "txtHasil";
            this.txtHasil.Size = new System.Drawing.Size(100, 22);
            this.txtHasil.TabIndex = 8;
            // 
            // btnTambah
            // 
            this.btnTambah.Location = new System.Drawing.Point(566, 144);
            this.btnTambah.Name = "btnTambah";
            this.btnTambah.Size = new System.Drawing.Size(75, 23);
            this.btnTambah.TabIndex = 9;
            this.btnTambah.Text = "Tambah";
            this.btnTambah.UseVisualStyleBackColor = true;
            this.btnTambah.Click += new System.EventHandler(this.btnTambah_Click);
            // 
            // btnKurang
            // 
            this.btnKurang.Location = new System.Drawing.Point(566, 192);
            this.btnKurang.Name = "btnKurang";
            this.btnKurang.Size = new System.Drawing.Size(75, 23);
            this.btnKurang.TabIndex = 10;
            this.btnKurang.Text = "Kurang ";
            this.btnKurang.UseVisualStyleBackColor = true;
            this.btnKurang.Click += new System.EventHandler(this.btnKurang_Click);
            // 
            // btnKali
            // 
            this.btnKali.Location = new System.Drawing.Point(566, 240);
            this.btnKali.Name = "btnKali";
            this.btnKali.Size = new System.Drawing.Size(75, 23);
            this.btnKali.TabIndex = 11;
            this.btnKali.Text = "Kali";
            this.btnKali.UseVisualStyleBackColor = true;
            this.btnKali.Click += new System.EventHandler(this.btnKali_Click);
            // 
            // btnBagi
            // 
            this.btnBagi.Location = new System.Drawing.Point(566, 289);
            this.btnBagi.Name = "btnBagi";
            this.btnBagi.Size = new System.Drawing.Size(75, 23);
            this.btnBagi.TabIndex = 12;
            this.btnBagi.Text = "Bagi";
            this.btnBagi.UseVisualStyleBackColor = true;
            this.btnBagi.Click += new System.EventHandler(this.btnBagi_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnBagi);
            this.Controls.Add(this.btnKali);
            this.Controls.Add(this.btnKurang);
            this.Controls.Add(this.btnTambah);
            this.Controls.Add(this.txtHasil);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtBilangan2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtBilangan1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.labelFromKalkulatroSederhana);
            this.Name = "Form3";
            this.Text = "From";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.From_FormClosed);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelFromKalkulatroSederhana;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtBilangan1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtBilangan2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtHasil;
        private System.Windows.Forms.Button btnTambah;
        private System.Windows.Forms.Button btnKurang;
        private System.Windows.Forms.Button btnKali;
        private System.Windows.Forms.Button btnBagi;
    }
}