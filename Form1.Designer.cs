namespace CashRegisterGUI
{
    partial class FrmCashRegister
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            nudAr = new NumericUpDown();
            btnAdd = new Button();
            btnExit = new Button();
            btnPay = new Button();
            txtTermeknev = new TextBox();
            lsbTermek = new ListBox();
            lbTetel = new Label();
            lbAll = new Label();
            lbReturn = new Label();
            nudFizet = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)nudAr).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudFizet).BeginInit();
            SuspendLayout();
            // 
            // nudAr
            // 
            nudAr.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            nudAr.Location = new Point(242, 120);
            nudAr.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudAr.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAr.Name = "nudAr";
            nudAr.Size = new Size(120, 23);
            nudAr.TabIndex = 0;
            nudAr.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(425, 120);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Hozzáadás";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(425, 643);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(75, 23);
            btnExit.TabIndex = 2;
            btnExit.Text = "Kilépés";
            btnExit.UseVisualStyleBackColor = true;
            // 
            // btnPay
            // 
            btnPay.Location = new Point(425, 528);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(75, 23);
            btnPay.TabIndex = 3;
            btnPay.Text = "Fizetés";
            btnPay.UseVisualStyleBackColor = true;
            // 
            // txtTermeknev
            // 
            txtTermeknev.Location = new Point(242, 67);
            txtTermeknev.Name = "txtTermeknev";
            txtTermeknev.PlaceholderText = "termék neve";
            txtTermeknev.Size = new Size(258, 23);
            txtTermeknev.TabIndex = 5;
            // 
            // lsbTermek
            // 
            lsbTermek.FormattingEnabled = true;
            lsbTermek.Location = new Point(105, 230);
            lsbTermek.Name = "lsbTermek";
            lsbTermek.Size = new Size(395, 169);
            lsbTermek.TabIndex = 6;
            // 
            // lbTetel
            // 
            lbTetel.AutoSize = true;
            lbTetel.Location = new Point(105, 461);
            lbTetel.Name = "lbTetel";
            lbTetel.Size = new Size(92, 15);
            lbTetel.TabIndex = 7;
            lbTetel.Text = "Tételek száma: 0";
            // 
            // lbAll
            // 
            lbAll.AutoSize = true;
            lbAll.Location = new Point(377, 461);
            lbAll.Name = "lbAll";
            lbAll.Size = new Size(80, 15);
            lbAll.TabIndex = 8;
            lbAll.Text = "Összesen: 0 Ft";
            // 
            // lbReturn
            // 
            lbReturn.AutoSize = true;
            lbReturn.Location = new Point(105, 605);
            lbReturn.Name = "lbReturn";
            lbReturn.Size = new Size(69, 15);
            lbReturn.TabIndex = 9;
            lbReturn.Text = "Visszajáró: -";
            // 
            // nudFizet
            // 
            nudFizet.CausesValidation = false;
            nudFizet.Location = new Point(259, 530);
            nudFizet.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudFizet.Name = "nudFizet";
            nudFizet.Size = new Size(120, 23);
            nudFizet.TabIndex = 10;
            // 
            // FrmCashRegister
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(593, 755);
            ControlBox = false;
            Controls.Add(nudFizet);
            Controls.Add(lbReturn);
            Controls.Add(lbAll);
            Controls.Add(lbTetel);
            Controls.Add(lsbTermek);
            Controls.Add(txtTermeknev);
            Controls.Add(btnPay);
            Controls.Add(btnExit);
            Controls.Add(btnAdd);
            Controls.Add(nudAr);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FrmCashRegister";
            Text = "Sarokbolt - pénztár";
            ((System.ComponentModel.ISupportInitialize)nudAr).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudFizet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown numericUpDown1;
        private Button button1;
        private Button button2;
        private Button button3;
        private TextBox txtTermeknev;
        private TextBox textBox2;
        private ListBox lsbTermek;
        private Label lbTetel;
        private Label lbAll;
        private Label lbReturn;
        private NumericUpDown nudAr;
        private Button btnAdd;
        private Button btnExit;
        private Button btnPay;
        private NumericUpDown nudFizet;
    }
}
