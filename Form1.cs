namespace CashRegisterGUI
{
    public partial class FrmCashRegister : Form
    {
        public FrmCashRegister()
        {
            InitializeComponent();
            btnExit.Click += BtnExit_Click;
            btnAdd.Click += BtnAdd_Click;
            btnPay.Click += BtnPay_Click;
        }

        private void BtnPay_Click(object? sender, EventArgs e)
        {
            fizet = (int)nudFizet.Value;
            if (fizet % 1 != 0) 
            {
                MessageBox.Show("Nem egész szám");
                return;
            }
            if (fizet < ossz) 
            {
                MessageBox.Show($"Még {ossz - fizet} Ft hiányzik");
                return;
            }
            if(fizet > ossz) 
            {
                lbReturn.Text = $"Visszajáró: {fizet-ossz}Ft";
                return;
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {

            if (txtTermeknev == null) 
            {
                MessageBox.Show("A termék neve üres");
                return;
            }
            lsbTermek.Items.AddRange(txtTermeknev.Text, nudAr.Value);
            txtTermeknev.Clear();
            ossz = ossz + (int)nudAr.Value;
            lbAll.Text = $"Összesen: {ossz}Ft";
            tetel = lsbTermek.Items.Count;
            lbTetel.Text = $"Tételek száma: {tetel/2}";
            
            
            
        }

        private void BtnExit_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }
        public int tetel = 0;
        public int fizet  = 0;
        public int ossz = 0;
    }
}
