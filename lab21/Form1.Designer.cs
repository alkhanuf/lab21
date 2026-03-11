namespace lab21
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtGrades;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Label lblFive;
        private System.Windows.Forms.Label lblFour;
        private System.Windows.Forms.Label lblThree;
        private System.Windows.Forms.Label lblTwo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txtGrades = new System.Windows.Forms.TextBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.lblFive = new System.Windows.Forms.Label();
            this.lblFour = new System.Windows.Forms.Label();
            this.lblThree = new System.Windows.Forms.Label();
            this.lblTwo = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(149, 9);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(209, 16);
            this.label1.TabIndex = 6;
            this.label1.Text = "введите оценки через пробел:";
            // 
            // txtGrades
            // 
            this.txtGrades.Location = new System.Drawing.Point(61, 39);
            this.txtGrades.Margin = new System.Windows.Forms.Padding(4);
            this.txtGrades.Multiline = true;
            this.txtGrades.Name = "txtGrades";
            this.txtGrades.Size = new System.Drawing.Size(391, 39);
            this.txtGrades.TabIndex = 5;
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(189, 97);
            this.btnCalculate.Margin = new System.Windows.Forms.Padding(4);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(133, 37);
            this.btnCalculate.TabIndex = 4;
            this.btnCalculate.Text = "подсчитать";
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // lblFive
            // 
            this.lblFive.AutoSize = true;
            this.lblFive.Location = new System.Drawing.Point(175, 168);
            this.lblFive.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFive.Name = "lblFive";
            this.lblFive.Size = new System.Drawing.Size(73, 16);
            this.lblFive.TabIndex = 3;
            this.lblFive.Text = "пятерок: 0";
            // 
            // lblFour
            // 
            this.lblFour.AutoSize = true;
            this.lblFour.Location = new System.Drawing.Point(175, 202);
            this.lblFour.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFour.Name = "lblFour";
            this.lblFour.Size = new System.Drawing.Size(83, 16);
            this.lblFour.TabIndex = 2;
            this.lblFour.Text = "четверок: 0";
            // 
            // lblThree
            // 
            this.lblThree.AutoSize = true;
            this.lblThree.Location = new System.Drawing.Point(175, 242);
            this.lblThree.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblThree.Name = "lblThree";
            this.lblThree.Size = new System.Drawing.Size(60, 16);
            this.lblThree.TabIndex = 1;
            this.lblThree.Text = "троек: 0";
            // 
            // lblTwo
            // 
            this.lblTwo.AutoSize = true;
            this.lblTwo.Location = new System.Drawing.Point(175, 279);
            this.lblTwo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTwo.Name = "lblTwo";
            this.lblTwo.Size = new System.Drawing.Size(60, 16);
            this.lblTwo.TabIndex = 0;
            this.lblTwo.Text = "двоек: 0";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(533, 394);
            this.Controls.Add(this.lblTwo);
            this.Controls.Add(this.lblThree);
            this.Controls.Add(this.lblFour);
            this.Controls.Add(this.lblFive);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.txtGrades);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "подсчет оценок";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
