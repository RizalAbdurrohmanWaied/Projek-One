namespace DPKProjek
{
    partial class FormMenu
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
            this.labelMenu = new System.Windows.Forms.Label();
            this.btnApk1 = new System.Windows.Forms.Button();
            this.btnApk2 = new System.Windows.Forms.Button();
            this.btnApk3 = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelMenu
            // 
            this.labelMenu.AutoSize = true;
            this.labelMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMenu.Location = new System.Drawing.Point(327, 78);
            this.labelMenu.Name = "labelMenu";
            this.labelMenu.Size = new System.Drawing.Size(89, 32);
            this.labelMenu.TabIndex = 1;
            this.labelMenu.Text = "menu";
            // 
            // btnApk1
            // 
            this.btnApk1.Location = new System.Drawing.Point(164, 192);
            this.btnApk1.Name = "btnApk1";
            this.btnApk1.Size = new System.Drawing.Size(116, 62);
            this.btnApk1.TabIndex = 2;
            this.btnApk1.Text = "Kalkulator Sederhana";
            this.btnApk1.UseVisualStyleBackColor = true;
            this.btnApk1.Click += new System.EventHandler(this.btnApk1_Click);
            // 
            // btnApk2
            // 
            this.btnApk2.Location = new System.Drawing.Point(324, 192);
            this.btnApk2.Name = "btnApk2";
            this.btnApk2.Size = new System.Drawing.Size(105, 68);
            this.btnApk2.TabIndex = 3;
            this.btnApk2.Text = "Input Profil";
            this.btnApk2.UseVisualStyleBackColor = true;
            this.btnApk2.Click += new System.EventHandler(this.btnApk2_Click);
            // 
            // btnApk3
            // 
            this.btnApk3.Location = new System.Drawing.Point(484, 192);
            this.btnApk3.Name = "btnApk3";
            this.btnApk3.Size = new System.Drawing.Size(103, 68);
            this.btnApk3.TabIndex = 4;
            this.btnApk3.Text = "Hitung Usia";
            this.btnApk3.UseVisualStyleBackColor = true;
            this.btnApk3.Click += new System.EventHandler(this.btnApk3_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(315, 294);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(101, 23);
            this.btnExit.TabIndex = 5;
            this.btnExit.Text = "Keluar Program";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // FormMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnApk3);
            this.Controls.Add(this.btnApk2);
            this.Controls.Add(this.btnApk1);
            this.Controls.Add(this.labelMenu);
            this.Name = "FormMenu";
            this.Text = "Menu";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelMenu;
        private System.Windows.Forms.Button btnApk1;
        private System.Windows.Forms.Button btnApk2;
        private System.Windows.Forms.Button btnApk3;
        private System.Windows.Forms.Button btnExit;
    }
}