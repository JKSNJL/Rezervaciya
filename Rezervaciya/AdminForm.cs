using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Rezervaciya
{
    public partial class AdminForm : Form
    {
        private readonly WebConnect _webConnect;

        public AdminForm(WebConnect webConnect)
        {
            InitializeComponent();
            _webConnect = webConnect;
        }

        private void EraseAuthDataBtn_Click(object sender, EventArgs e)
        {
            _webConnect.Auth.Logout();
            this.DialogResult = DialogResult.Retry;
            this.Close();
        }
    }
}
