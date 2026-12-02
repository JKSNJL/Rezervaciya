using System;
using System.Windows.Forms;

namespace Rezervaciya
{
    public partial class MainForm : Form
    {
        private readonly WebConnect _webConnect;

        public MainForm(WebConnect webConnect)
        {
            InitializeComponent();
            _webConnect = webConnect;
        }

        private void eraseAuthDataBtn_Click(object sender, EventArgs e)
        {
            _webConnect.clearSavedCredentials();

            this.DialogResult = DialogResult.Retry;
            this.Close();
        }
    }
}