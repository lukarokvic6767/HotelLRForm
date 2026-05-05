using System;
using System.Windows.Forms;

namespace HotelLRForm
{
    public partial class LoginForma : Form
    {
        Baza b = new Baza();

        public LoginForma()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text.Trim();

            if (user == "" || pass == "")
            {
                lblMsg.Text = "Popuni sva polja!";
                return;
            }

            string uloga = b.ProveraKorisnika(user, pass);

            if (uloga != null)
            {
                Hide();

                MainForma mf = new MainForma(user, uloga);
                mf.ShowDialog();

                txtPass.Text = "";
                lblMsg.Text = "";
                Show();
                txtUser.Focus();
            }
            else
            {
                lblMsg.Text = "Pogrešno ime ili lozinka!";
            }
        }
    }
}
