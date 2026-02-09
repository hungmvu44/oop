namespace Bank
{
    public partial class Form1 : Form
    {
        private readonly List<BankAccount> _accounts = new List<BankAccount>();
        public Form1()
        {
            InitializeComponent();
        }

        private void CreateAccount_Click(object sender, EventArgs e)
        {
            if (OwnerTxt.Text == "")
            {
                MessageBox.Show("Please enter an owner name.");
                return;
            }
            _accounts.Add(new BankAccount(OwnerTxt.Text));
            RefreshGrid();
            //remove text from the owner textbox
            OwnerTxt.Text = string.Empty;
        }

        private void RefreshGrid()
        {
            BankAccountsGrid.DataSource = null;
            BankAccountsGrid.DataSource = _accounts;
        }

        private void DepositBtn_Click(object sender, EventArgs e)
        {
            if (BankAccountsGrid.CurrentRow == null)
            {
                MessageBox.Show("Please select an account to deposit to.");
                return;
            }

            if (AmountNumb.Value <= 0)
            {
                MessageBox.Show("Please enter a valid amount to deposit.");
                return;
            }

            BankAccount? selectedBankAccount =
                BankAccountsGrid.CurrentRow.DataBoundItem as BankAccount;

            if (selectedBankAccount == null)
            {
                MessageBox.Show("Invalid account selected.");
                return;
            }

            selectedBankAccount.Balance += AmountNumb.Value;
            RefreshGrid();
            AmountNumb.Value = 0;
        }

    }
}
