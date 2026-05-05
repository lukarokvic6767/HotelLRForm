using System;
using System.Windows.Forms;

namespace HotelLRForm
{
    public partial class MainForma : Form
    {
        Baza b = new Baza();

        string user;
        string uloga;

        public MainForma()
        {
            InitializeComponent();
        }

        public MainForma(string user, string uloga)
        {
            this.user = user;
            this.uloga = uloga;

            InitializeComponent();

            this.Text = "Hotel Sistem - " + user + " (" + uloga + ")";
            lblInfo.Text = "Korisnik: " + user + " | Uloga: " + uloga;

            if (uloga != "admin")
                tabovi.TabPages.Remove(tabKorisnici);

            UcitajSve();
        }

        void UcitajSve()
        {
            if (uloga == "admin") PrikaziKorisnike();
            PrikaziSobe();
            PrikaziGoste();
            PrikaziDugovanja();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnUnosKorisnik_Click(object sender, EventArgs e)
        {
            string ime = txtIme.Text.Trim();
            string pass = txtPass.Text.Trim();

            if (ime == "" || pass == "")
            {
                lblKorisnik.Text = "Popuni ime i lozinku!";
                return;
            }

            if (ime.Length < 3 || pass.Length < 4)
            {
                lblKorisnik.Text = "Ime min 3, lozinka min 4 karaktera!";
                return;
            }

            if (ime.Contains(" ") || pass.Contains(" "))
            {
                lblKorisnik.Text = "Bez razmaka!";
                return;
            }

            int rez = b.UnosKorisnika(ime, pass, "user");

            if (rez == 0) lblKorisnik.Text = "Korisnik dodat!";
            else if (rez == 1) lblKorisnik.Text = "Korisnik već postoji!";
            else lblKorisnik.Text = "Greška!";

            PrikaziKorisnike();
        }

        private void btnIzmenaKorisnik_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtKorisnikID.Text, out id))
            {
                lblKorisnik.Text = "Unesi ID!";
                return;
            }

            string ime = txtNovoIme.Text.Trim();
            string pass = txtNovPass.Text.Trim();

            if (ime == "" || pass == "")
            {
                lblKorisnik.Text = "Popuni novo ime i lozinku!";
                return;
            }

            int rez = b.IzmenaKorisnika(id, ime, pass);

            if (rez == 0) lblKorisnik.Text = "Izmenjeno!";
            else if (rez == 1) lblKorisnik.Text = "Korisnik ne postoji!";
            else if (rez == 2) lblKorisnik.Text = "Ime već postoji!";
            else lblKorisnik.Text = "Greška!";

            PrikaziKorisnike();
        }

        private void btnBrisanjeKorisnik_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtBrisanjeKorisnikID.Text, out id))
            {
                lblKorisnik.Text = "Unesi ID!";
                return;
            }

            int rez = b.BrisanjeKorisnika(id);
            lblKorisnik.Text = rez == 0 ? "Obrisano!" : "Greška!";
            PrikaziKorisnike();
        }

        private void btnPrikazKorisnik_Click(object sender, EventArgs e)
        {
            PrikaziKorisnike();
        }

        void PrikaziKorisnike()
        {
            if (gridKorisnik != null)
                gridKorisnik.DataSource = b.PrikazKorisnika();
        }

        private void btnUnosSoba_Click(object sender, EventArgs e)
        {
            int klasa, prima;
            if (!int.TryParse(txtKlasa.Text, out klasa) || !int.TryParse(txtPrima.Text, out prima))
            {
                lblSoba.Text = "Unesi validne brojeve!";
                return;
            }

            int rez = b.UnosSobe(klasa, prima);
            lblSoba.Text = rez == 0 ? "Soba dodata!" : "Greška!";
            PrikaziSobe();
        }

        private void btnIzmenaSoba_Click(object sender, EventArgs e)
        {
            int id, klasa, prima;
            if (!int.TryParse(txtIzmenaSobaID.Text, out id) ||
                !int.TryParse(txtIzmenaKlasa.Text, out klasa) ||
                !int.TryParse(txtIzmenaPrima.Text, out prima))
            {
                lblSoba.Text = "Popuni validne brojeve!";
                return;
            }

            int rez = b.IzmenaSobe(id, klasa, prima);
            lblSoba.Text = rez == 0 ? "Soba izmenjena!" : "Greška!";
            PrikaziSobe();
        }

        private void btnBrisanjeSoba_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtBrisanjeSobaID.Text, out id))
            {
                lblSoba.Text = "Unesi ID sobe!";
                return;
            }

            int rez = b.BrisanjeSobe(id);

            if (rez == 0) lblSoba.Text = "Soba obrisana!";
            else if (rez == 1) lblSoba.Text = "Soba ima goste!";
            else lblSoba.Text = "Greška!";

            PrikaziSobe();
        }

        private void btnPrikazSoba_Click(object sender, EventArgs e)
        {
            PrikaziSobe();
        }

        void PrikaziSobe()
        {
            if (gridSoba != null)
                gridSoba.DataSource = b.PrikazSoba();
        }

        private void btnUnosGost_Click(object sender, EventArgs e)
        {
            int sobaId;
            DateTime od, ddo;

            if (!int.TryParse(txtGostSobaID.Text, out sobaId))
            {
                lblGost.Text = "Unesi Soba ID!";
                return;
            }

            if (!DateTime.TryParse(txtOd.Text, out od) || !DateTime.TryParse(txtDo.Text, out ddo))
            {
                lblGost.Text = "Unesi validne datume!";
                return;
            }

            if (od >= ddo)
            {
                lblGost.Text = "Datum DO mora biti veći!";
                return;
            }

            int rez = b.UnosGosta(sobaId, od, ddo);

            if (rez == 0) lblGost.Text = "Gost dodat!";
            else if (rez == 2) lblGost.Text = "Soba je puna u tom periodu!";
            else lblGost.Text = "Greška!";

            PrikaziGoste();
            PrikaziSobe();
        }

        private void btnIzmenaGost_Click(object sender, EventArgs e)
        {
            int gostId, sobaId;
            DateTime od, ddo;

            if (!int.TryParse(txtIzmenaGostID.Text, out gostId) ||
                !int.TryParse(txtIzmenaGostSobaID.Text, out sobaId))
            {
                lblGost.Text = "Unesi validne ID vrednosti!";
                return;
            }

            if (!DateTime.TryParse(txtIzmenaOd.Text, out od) || !DateTime.TryParse(txtIzmenaDo.Text, out ddo))
            {
                lblGost.Text = "Unesi validne datume!";
                return;
            }

            if (od >= ddo)
            {
                lblGost.Text = "Datum DO mora biti veći!";
                return;
            }

            int rez = b.IzmenaGosta(gostId, sobaId, od, ddo);

            if (rez == 0) lblGost.Text = "Gost izmenjen!";
            else if (rez == 1) lblGost.Text = "Gost ne postoji!";
            else if (rez == 2) lblGost.Text = "Soba je puna!";
            else if (rez == 3) lblGost.Text = "Soba ne postoji!";
            else lblGost.Text = "Greška!";

            PrikaziGoste();
            PrikaziSobe();
        }

        private void btnBrisanjeGost_Click(object sender, EventArgs e)
        {
            int gostId;
            if (!int.TryParse(txtBrisanjeGostID.Text, out gostId))
            {
                lblGost.Text = "Unesi Gost ID!";
                return;
            }

            int rez = b.BrisanjeGosta(gostId);

            if (rez == 0) lblGost.Text = "Gost obrisan!";
            else if (rez == 1) lblGost.Text = "Gost ne postoji!";
            else lblGost.Text = "Greška!";

            PrikaziGoste();
            PrikaziSobe();
        }

        private void btnPrikazGost_Click(object sender, EventArgs e)
        {
            PrikaziGoste();
        }

        void PrikaziGoste()
        {
            if (gridGost != null)
                gridGost.DataSource = b.PrikazGost();
        }

        private void btnFiltrirajSobe_Click(object sender, EventArgs e)
        {
            DateTime od, ddo;

            if (!DateTime.TryParse(txtOdFilter.Text, out od) || !DateTime.TryParse(txtDoFilter.Text, out ddo))
            {
                lblSlobodne.Text = "Unesi validne datume!";
                return;
            }

            if (od >= ddo)
            {
                lblSlobodne.Text = "Datum DO mora biti veći!";
                return;
            }

            gridSlobodne.DataSource = b.SlobodneSobe(od, ddo);
        }

        private void btnUnosDug_Click(object sender, EventArgs e)
        {
            int gostId, otplaceno;

            if (!int.TryParse(txtDugGostID.Text, out gostId) || !int.TryParse(txtOtplaceno.Text, out otplaceno))
            {
                lblDug.Text = "Unesi validne brojeve!";
                return;
            }

            int rez = b.UnosDugovanja(gostId, otplaceno);

            if (rez == 0) lblDug.Text = "Uplata uspešna!";
            else if (rez == 2) lblDug.Text = "Ne možeš uplatiti više nego što se duguje!";
            else if (rez == 3) lblDug.Text = "Gost ne postoji!";
            else lblDug.Text = "Greška!";

            PrikaziDugovanja();
        }

        private void btnBrisanjeDug_Click(object sender, EventArgs e)
        {
            int dugId;
            if (!int.TryParse(txtDugID.Text, out dugId))
            {
                lblDug.Text = "Unesi Dug ID!";
                return;
            }

            int rez = b.BrisanjeDugovanja(dugId);
            lblDug.Text = rez == 0 ? "Dug obrisan!" : "Greška!";
            PrikaziDugovanja();
        }

        private void btnPrikazDug_Click(object sender, EventArgs e)
        {
            PrikaziDugovanja();
        }

        void PrikaziDugovanja()
        {
            if (gridDug != null)
                gridDug.DataSource = b.PrikazDugovanja();
        }
    }
}
