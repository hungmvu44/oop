namespace Bank
{
    partial class Form1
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
            label1 = new Label();
            label2 = new Label();
            AmountNumb = new NumericUpDown();
            OwnerTxt = new TextBox();
            BankAccountsGrid = new DataGridView();
            CreateAccount = new Button();
            button2 = new Button();
            button3 = new Button();
            ((System.ComponentModel.ISupportInitialize)AmountNumb).BeginInit();
            ((System.ComponentModel.ISupportInitialize)BankAccountsGrid).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(103, 113);
            label1.Name = "label1";
            label1.Size = new Size(45, 15);
            label1.TabIndex = 0;
            label1.Text = "Owner:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(103, 268);
            label2.Name = "label2";
            label2.Size = new Size(54, 15);
            label2.TabIndex = 1;
            label2.Text = "Amount:";
            // 
            // AmountNumb
            // 
            AmountNumb.Location = new Point(175, 266);
            AmountNumb.Name = "AmountNumb";
            AmountNumb.Size = new Size(120, 23);
            AmountNumb.TabIndex = 2;
            // 
            // OwnerTxt
            // 
            OwnerTxt.Location = new Point(171, 112);
            OwnerTxt.Name = "OwnerTxt";
            OwnerTxt.Size = new Size(100, 23);
            OwnerTxt.TabIndex = 3;
            // 
            // BankAccountsGrid
            // 
            BankAccountsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            BankAccountsGrid.Location = new Point(379, 97);
            BankAccountsGrid.Name = "BankAccountsGrid";
            BankAccountsGrid.Size = new Size(340, 192);
            BankAccountsGrid.TabIndex = 4;
            // 
            // CreateAccount
            // 
            CreateAccount.Location = new Point(175, 169);
            CreateAccount.Name = "CreateAccount";
            CreateAccount.Size = new Size(120, 54);
            CreateAccount.TabIndex = 5;
            CreateAccount.Text = "Create Account";
            CreateAccount.UseVisualStyleBackColor = true;
            CreateAccount.Click += CreateAccount_Click;
            // 
            // button2
            // 
            button2.Location = new Point(379, 295);
            button2.Name = "button2";
            button2.Size = new Size(120, 54);
            button2.TabIndex = 6;
            button2.Text = "Deposit";
            button2.UseVisualStyleBackColor = true;
            button2.Click += DepositBtn_Click;
            // 
            // button3
            // 
            button3.Location = new Point(599, 295);
            button3.Name = "button3";
            button3.Size = new Size(120, 54);
            button3.TabIndex = 7;
            button3.Text = "Withdraw";
            button3.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(CreateAccount);
            Controls.Add(BankAccountsGrid);
            Controls.Add(OwnerTxt);
            Controls.Add(AmountNumb);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)AmountNumb).EndInit();
            ((System.ComponentModel.ISupportInitialize)BankAccountsGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private NumericUpDown AmountNumb;
        private TextBox OwnerTxt;
        private DataGridView BankAccountsGrid;
        private Button CreateAccount;
        private Button button2;
        private Button button3;
    }
}
