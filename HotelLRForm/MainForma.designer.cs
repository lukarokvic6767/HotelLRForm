namespace HotelLRForm
{
    partial class MainForma
    {

        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblNaslov;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.TabControl tabovi;
        private System.Windows.Forms.TabPage tabKorisnici;
        private System.Windows.Forms.TabPage tabSobe;
        private System.Windows.Forms.TabPage tabGosti;
        private System.Windows.Forms.TabPage tabSlobodne;
        private System.Windows.Forms.TabPage tabDugovanja;

        private System.Windows.Forms.TextBox txtIme, txtPass, txtKorisnikID, txtNovoIme, txtNovPass, txtBrisanjeKorisnikID;
        private System.Windows.Forms.Label lblKorisnik;
        private System.Windows.Forms.DataGridView gridKorisnik;

        private System.Windows.Forms.TextBox txtKlasa, txtPrima, txtIzmenaSobaID, txtIzmenaKlasa, txtIzmenaPrima, txtBrisanjeSobaID;
        private System.Windows.Forms.Label lblSoba;
        private System.Windows.Forms.DataGridView gridSoba;

        private System.Windows.Forms.TextBox txtGostSobaID, txtOd, txtDo, txtIzmenaGostID, txtIzmenaGostSobaID, txtIzmenaOd, txtIzmenaDo, txtBrisanjeGostID;
        private System.Windows.Forms.Label lblGost;
        private System.Windows.Forms.DataGridView gridGost;

        private System.Windows.Forms.TextBox txtOdFilter, txtDoFilter;
        private System.Windows.Forms.Label lblSlobodne;
        private System.Windows.Forms.DataGridView gridSlobodne;

        private System.Windows.Forms.TextBox txtDugGostID, txtOtplaceno, txtDugID;
        private System.Windows.Forms.Label lblDug;
        private System.Windows.Forms.DataGridView gridDug;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }


        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblNaslov = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.tabovi = new System.Windows.Forms.TabControl();
            this.tabKorisnici = new System.Windows.Forms.TabPage();
            this.grpUnosK = new System.Windows.Forms.GroupBox();
            this.lblIme = new System.Windows.Forms.Label();
            this.txtIme = new System.Windows.Forms.TextBox();
            this.lblPassK = new System.Windows.Forms.Label();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.btnUnosK = new System.Windows.Forms.Button();
            this.grpIzmK = new System.Windows.Forms.GroupBox();
            this.lblKID = new System.Windows.Forms.Label();
            this.txtKorisnikID = new System.Windows.Forms.TextBox();
            this.lblNovoIme = new System.Windows.Forms.Label();
            this.txtNovoIme = new System.Windows.Forms.TextBox();
            this.lblNovPass = new System.Windows.Forms.Label();
            this.txtNovPass = new System.Windows.Forms.TextBox();
            this.btnIzmK = new System.Windows.Forms.Button();
            this.grpBrisK = new System.Windows.Forms.GroupBox();
            this.lblBrisKID = new System.Windows.Forms.Label();
            this.txtBrisanjeKorisnikID = new System.Windows.Forms.TextBox();
            this.btnBrisK = new System.Windows.Forms.Button();
            this.btnPrikazK = new System.Windows.Forms.Button();
            this.lblKorisnik = new System.Windows.Forms.Label();
            this.gridKorisnik = new System.Windows.Forms.DataGridView();
            this.tabSobe = new System.Windows.Forms.TabPage();
            this.grpUnosS = new System.Windows.Forms.GroupBox();
            this.lblKlasa = new System.Windows.Forms.Label();
            this.txtKlasa = new System.Windows.Forms.TextBox();
            this.lblPrima = new System.Windows.Forms.Label();
            this.txtPrima = new System.Windows.Forms.TextBox();
            this.btnUnosS = new System.Windows.Forms.Button();
            this.grpIzmS = new System.Windows.Forms.GroupBox();
            this.lblIzmSobaID = new System.Windows.Forms.Label();
            this.txtIzmenaSobaID = new System.Windows.Forms.TextBox();
            this.lblIzmKlasa = new System.Windows.Forms.Label();
            this.txtIzmenaKlasa = new System.Windows.Forms.TextBox();
            this.lblIzmPrima = new System.Windows.Forms.Label();
            this.txtIzmenaPrima = new System.Windows.Forms.TextBox();
            this.btnIzmS = new System.Windows.Forms.Button();
            this.grpBrisS = new System.Windows.Forms.GroupBox();
            this.lblBrisSobaID = new System.Windows.Forms.Label();
            this.txtBrisanjeSobaID = new System.Windows.Forms.TextBox();
            this.btnBrisS = new System.Windows.Forms.Button();
            this.btnPrikazS = new System.Windows.Forms.Button();
            this.lblSoba = new System.Windows.Forms.Label();
            this.gridSoba = new System.Windows.Forms.DataGridView();
            this.tabGosti = new System.Windows.Forms.TabPage();
            this.grpUnosG = new System.Windows.Forms.GroupBox();
            this.lblGostSobaID = new System.Windows.Forms.Label();
            this.txtGostSobaID = new System.Windows.Forms.TextBox();
            this.lblOd = new System.Windows.Forms.Label();
            this.txtOd = new System.Windows.Forms.TextBox();
            this.lblDo = new System.Windows.Forms.Label();
            this.txtDo = new System.Windows.Forms.TextBox();
            this.btnUnosG = new System.Windows.Forms.Button();
            this.grpIzmG = new System.Windows.Forms.GroupBox();
            this.lblIzmGostID = new System.Windows.Forms.Label();
            this.txtIzmenaGostID = new System.Windows.Forms.TextBox();
            this.lblIzmGostSobaID = new System.Windows.Forms.Label();
            this.txtIzmenaGostSobaID = new System.Windows.Forms.TextBox();
            this.lblIzmOd = new System.Windows.Forms.Label();
            this.txtIzmenaOd = new System.Windows.Forms.TextBox();
            this.lblIzmDo = new System.Windows.Forms.Label();
            this.txtIzmenaDo = new System.Windows.Forms.TextBox();
            this.btnIzmG = new System.Windows.Forms.Button();
            this.grpBrisG = new System.Windows.Forms.GroupBox();
            this.lblBrisGostID = new System.Windows.Forms.Label();
            this.txtBrisanjeGostID = new System.Windows.Forms.TextBox();
            this.btnBrisG = new System.Windows.Forms.Button();
            this.btnPrikazG = new System.Windows.Forms.Button();
            this.lblGost = new System.Windows.Forms.Label();
            this.gridGost = new System.Windows.Forms.DataGridView();
            this.tabSlobodne = new System.Windows.Forms.TabPage();
            this.grpSlob = new System.Windows.Forms.GroupBox();
            this.lblOdFilter = new System.Windows.Forms.Label();
            this.txtOdFilter = new System.Windows.Forms.TextBox();
            this.lblDoFilter = new System.Windows.Forms.Label();
            this.txtDoFilter = new System.Windows.Forms.TextBox();
            this.btnPrikazSl = new System.Windows.Forms.Button();
            this.lblSlobodne = new System.Windows.Forms.Label();
            this.gridSlobodne = new System.Windows.Forms.DataGridView();
            this.tabDugovanja = new System.Windows.Forms.TabPage();
            this.grpDugUnos = new System.Windows.Forms.GroupBox();
            this.lblDugGostID = new System.Windows.Forms.Label();
            this.txtDugGostID = new System.Windows.Forms.TextBox();
            this.lblOtplaceno = new System.Windows.Forms.Label();
            this.txtOtplaceno = new System.Windows.Forms.TextBox();
            this.btnUnosD = new System.Windows.Forms.Button();
            this.grpDugBris = new System.Windows.Forms.GroupBox();
            this.lblDugID = new System.Windows.Forms.Label();
            this.txtDugID = new System.Windows.Forms.TextBox();
            this.btnBrisD = new System.Windows.Forms.Button();
            this.btnPrikazD = new System.Windows.Forms.Button();
            this.lblDug = new System.Windows.Forms.Label();
            this.gridDug = new System.Windows.Forms.DataGridView();
            this.pnlHeader.SuspendLayout();
            this.tabovi.SuspendLayout();
            this.tabKorisnici.SuspendLayout();
            this.grpUnosK.SuspendLayout();
            this.grpIzmK.SuspendLayout();
            this.grpBrisK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridKorisnik)).BeginInit();
            this.tabSobe.SuspendLayout();
            this.grpUnosS.SuspendLayout();
            this.grpIzmS.SuspendLayout();
            this.grpBrisS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridSoba)).BeginInit();
            this.tabGosti.SuspendLayout();
            this.grpUnosG.SuspendLayout();
            this.grpIzmG.SuspendLayout();
            this.grpBrisG.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridGost)).BeginInit();
            this.tabSlobodne.SuspendLayout();
            this.grpSlob.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridSlobodne)).BeginInit();
            this.tabDugovanja.SuspendLayout();
            this.grpDugUnos.SuspendLayout();
            this.grpDugBris.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDug)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblNaslov);
            this.pnlHeader.Controls.Add(this.lblInfo);
            this.pnlHeader.Controls.Add(this.btnLogout);
            this.pnlHeader.Location = new System.Drawing.Point(18, 15);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1040, 75);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblNaslov
            // 
            this.lblNaslov.Font = new System.Drawing.Font("Arial", 20F, System.Drawing.FontStyle.Bold);
            this.lblNaslov.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblNaslov.Location = new System.Drawing.Point(20, 10);
            this.lblNaslov.Name = "lblNaslov";
            this.lblNaslov.Size = new System.Drawing.Size(320, 35);
            this.lblNaslov.TabIndex = 0;
            this.lblNaslov.Text = "Hotel Sistem";
            // 
            // lblInfo
            // 
            this.lblInfo.ForeColor = System.Drawing.Color.Gray;
            this.lblInfo.Location = new System.Drawing.Point(23, 45);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(500, 20);
            this.lblInfo.TabIndex = 1;
            this.lblInfo.Text = "Korisnik:";
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(910, 22);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(100, 32);
            this.btnLogout.TabIndex = 2;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // tabovi
            // 
            this.tabovi.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabovi.Controls.Add(this.tabKorisnici);
            this.tabovi.Controls.Add(this.tabSobe);
            this.tabovi.Controls.Add(this.tabGosti);
            this.tabovi.Controls.Add(this.tabSlobodne);
            this.tabovi.Controls.Add(this.tabDugovanja);
            this.tabovi.Font = new System.Drawing.Font("Arial", 9.5F);
            this.tabovi.Location = new System.Drawing.Point(18, 105);
            this.tabovi.Name = "tabovi";
            this.tabovi.SelectedIndex = 0;
            this.tabovi.Size = new System.Drawing.Size(1040, 590);
            this.tabovi.TabIndex = 1;
            // 
            // tabKorisnici
            // 
            this.tabKorisnici.BackColor = System.Drawing.Color.White;
            this.tabKorisnici.Controls.Add(this.grpUnosK);
            this.tabKorisnici.Controls.Add(this.grpIzmK);
            this.tabKorisnici.Controls.Add(this.grpBrisK);
            this.tabKorisnici.Controls.Add(this.btnPrikazK);
            this.tabKorisnici.Controls.Add(this.lblKorisnik);
            this.tabKorisnici.Controls.Add(this.gridKorisnik);
            this.tabKorisnici.Location = new System.Drawing.Point(4, 25);
            this.tabKorisnici.Name = "tabKorisnici";
            this.tabKorisnici.Size = new System.Drawing.Size(1032, 561);
            this.tabKorisnici.TabIndex = 0;
            this.tabKorisnici.Text = "Korisnici";
            // 
            // grpUnosK
            // 
            this.grpUnosK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.grpUnosK.Controls.Add(this.lblIme);
            this.grpUnosK.Controls.Add(this.txtIme);
            this.grpUnosK.Controls.Add(this.lblPassK);
            this.grpUnosK.Controls.Add(this.txtPass);
            this.grpUnosK.Controls.Add(this.btnUnosK);
            this.grpUnosK.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.grpUnosK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.grpUnosK.Location = new System.Drawing.Point(20, 18);
            this.grpUnosK.Name = "grpUnosK";
            this.grpUnosK.Size = new System.Drawing.Size(270, 170);
            this.grpUnosK.TabIndex = 0;
            this.grpUnosK.TabStop = false;
            this.grpUnosK.Text = "Unos korisnika";
            // 
            // lblIme
            // 
            this.lblIme.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblIme.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblIme.Location = new System.Drawing.Point(20, 35);
            this.lblIme.Name = "lblIme";
            this.lblIme.Size = new System.Drawing.Size(110, 20);
            this.lblIme.TabIndex = 0;
            this.lblIme.Text = "Ime:";
            // 
            // txtIme
            // 
            this.txtIme.Location = new System.Drawing.Point(130, 32);
            this.txtIme.Name = "txtIme";
            this.txtIme.Size = new System.Drawing.Size(125, 21);
            this.txtIme.TabIndex = 1;
            // 
            // lblPassK
            // 
            this.lblPassK.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPassK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblPassK.Location = new System.Drawing.Point(20, 72);
            this.lblPassK.Name = "lblPassK";
            this.lblPassK.Size = new System.Drawing.Size(110, 20);
            this.lblPassK.TabIndex = 2;
            this.lblPassK.Text = "Lozinka:";
            // 
            // txtPass
            // 
            this.txtPass.Location = new System.Drawing.Point(130, 69);
            this.txtPass.Name = "txtPass";
            this.txtPass.Size = new System.Drawing.Size(125, 21);
            this.txtPass.TabIndex = 3;
            // 
            // btnUnosK
            // 
            this.btnUnosK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnUnosK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUnosK.ForeColor = System.Drawing.Color.White;
            this.btnUnosK.Location = new System.Drawing.Point(110, 108);
            this.btnUnosK.Name = "btnUnosK";
            this.btnUnosK.Size = new System.Drawing.Size(135, 32);
            this.btnUnosK.TabIndex = 4;
            this.btnUnosK.Text = "Unesi korisnika";
            this.btnUnosK.UseVisualStyleBackColor = false;
            this.btnUnosK.Click += new System.EventHandler(this.btnUnosKorisnik_Click);
            // 
            // grpIzmK
            // 
            this.grpIzmK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.grpIzmK.Controls.Add(this.lblKID);
            this.grpIzmK.Controls.Add(this.txtKorisnikID);
            this.grpIzmK.Controls.Add(this.lblNovoIme);
            this.grpIzmK.Controls.Add(this.txtNovoIme);
            this.grpIzmK.Controls.Add(this.lblNovPass);
            this.grpIzmK.Controls.Add(this.txtNovPass);
            this.grpIzmK.Controls.Add(this.btnIzmK);
            this.grpIzmK.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.grpIzmK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.grpIzmK.Location = new System.Drawing.Point(310, 18);
            this.grpIzmK.Name = "grpIzmK";
            this.grpIzmK.Size = new System.Drawing.Size(320, 200);
            this.grpIzmK.TabIndex = 1;
            this.grpIzmK.TabStop = false;
            this.grpIzmK.Text = "Izmena korisnika";
            // 
            // lblKID
            // 
            this.lblKID.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblKID.Location = new System.Drawing.Point(20, 35);
            this.lblKID.Name = "lblKID";
            this.lblKID.Size = new System.Drawing.Size(110, 20);
            this.lblKID.TabIndex = 0;
            this.lblKID.Text = "ID:";
            // 
            // txtKorisnikID
            // 
            this.txtKorisnikID.Location = new System.Drawing.Point(135, 32);
            this.txtKorisnikID.Name = "txtKorisnikID";
            this.txtKorisnikID.Size = new System.Drawing.Size(145, 21);
            this.txtKorisnikID.TabIndex = 1;
            // 
            // lblNovoIme
            // 
            this.lblNovoIme.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblNovoIme.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblNovoIme.Location = new System.Drawing.Point(20, 72);
            this.lblNovoIme.Name = "lblNovoIme";
            this.lblNovoIme.Size = new System.Drawing.Size(110, 20);
            this.lblNovoIme.TabIndex = 2;
            this.lblNovoIme.Text = "Novo ime:";
            // 
            // txtNovoIme
            // 
            this.txtNovoIme.Location = new System.Drawing.Point(135, 69);
            this.txtNovoIme.Name = "txtNovoIme";
            this.txtNovoIme.Size = new System.Drawing.Size(145, 21);
            this.txtNovoIme.TabIndex = 3;
            // 
            // lblNovPass
            // 
            this.lblNovPass.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblNovPass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblNovPass.Location = new System.Drawing.Point(20, 109);
            this.lblNovPass.Name = "lblNovPass";
            this.lblNovPass.Size = new System.Drawing.Size(110, 20);
            this.lblNovPass.TabIndex = 4;
            this.lblNovPass.Text = "Nova lozinka:";
            // 
            // txtNovPass
            // 
            this.txtNovPass.Location = new System.Drawing.Point(135, 106);
            this.txtNovPass.Name = "txtNovPass";
            this.txtNovPass.Size = new System.Drawing.Size(145, 21);
            this.txtNovPass.TabIndex = 5;
            // 
            // btnIzmK
            // 
            this.btnIzmK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnIzmK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIzmK.ForeColor = System.Drawing.Color.White;
            this.btnIzmK.Location = new System.Drawing.Point(135, 145);
            this.btnIzmK.Name = "btnIzmK";
            this.btnIzmK.Size = new System.Drawing.Size(135, 32);
            this.btnIzmK.TabIndex = 6;
            this.btnIzmK.Text = "Izmeni korisnika";
            this.btnIzmK.UseVisualStyleBackColor = false;
            this.btnIzmK.Click += new System.EventHandler(this.btnIzmenaKorisnik_Click);
            // 
            // grpBrisK
            // 
            this.grpBrisK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(247)))), ((int)(((byte)(247)))));
            this.grpBrisK.Controls.Add(this.lblBrisKID);
            this.grpBrisK.Controls.Add(this.txtBrisanjeKorisnikID);
            this.grpBrisK.Controls.Add(this.btnBrisK);
            this.grpBrisK.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.grpBrisK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.grpBrisK.Location = new System.Drawing.Point(650, 18);
            this.grpBrisK.Name = "grpBrisK";
            this.grpBrisK.Size = new System.Drawing.Size(300, 150);
            this.grpBrisK.TabIndex = 2;
            this.grpBrisK.TabStop = false;
            this.grpBrisK.Text = "Brisanje korisnika";
            // 
            // lblBrisKID
            // 
            this.lblBrisKID.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBrisKID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblBrisKID.Location = new System.Drawing.Point(20, 35);
            this.lblBrisKID.Name = "lblBrisKID";
            this.lblBrisKID.Size = new System.Drawing.Size(110, 20);
            this.lblBrisKID.TabIndex = 0;
            this.lblBrisKID.Text = "ID korisnika:";
            // 
            // txtBrisanjeKorisnikID
            // 
            this.txtBrisanjeKorisnikID.Location = new System.Drawing.Point(153, 32);
            this.txtBrisanjeKorisnikID.Name = "txtBrisanjeKorisnikID";
            this.txtBrisanjeKorisnikID.Size = new System.Drawing.Size(127, 21);
            this.txtBrisanjeKorisnikID.TabIndex = 1;
            // 
            // btnBrisK
            // 
            this.btnBrisK.BackColor = System.Drawing.Color.Firebrick;
            this.btnBrisK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrisK.ForeColor = System.Drawing.Color.White;
            this.btnBrisK.Location = new System.Drawing.Point(135, 75);
            this.btnBrisK.Name = "btnBrisK";
            this.btnBrisK.Size = new System.Drawing.Size(135, 32);
            this.btnBrisK.TabIndex = 2;
            this.btnBrisK.Text = "Obriši korisnika";
            this.btnBrisK.UseVisualStyleBackColor = false;
            this.btnBrisK.Click += new System.EventHandler(this.btnBrisanjeKorisnik_Click);
            // 
            // btnPrikazK
            // 
            this.btnPrikazK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnPrikazK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrikazK.ForeColor = System.Drawing.Color.White;
            this.btnPrikazK.Location = new System.Drawing.Point(20, 230);
            this.btnPrikazK.Name = "btnPrikazK";
            this.btnPrikazK.Size = new System.Drawing.Size(135, 32);
            this.btnPrikazK.TabIndex = 3;
            this.btnPrikazK.Text = "Prikaži korisnike";
            this.btnPrikazK.UseVisualStyleBackColor = false;
            this.btnPrikazK.Click += new System.EventHandler(this.btnPrikazKorisnik_Click);
            // 
            // lblKorisnik
            // 
            this.lblKorisnik.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblKorisnik.ForeColor = System.Drawing.Color.Firebrick;
            this.lblKorisnik.Location = new System.Drawing.Point(20, 270);
            this.lblKorisnik.Name = "lblKorisnik";
            this.lblKorisnik.Size = new System.Drawing.Size(920, 25);
            this.lblKorisnik.TabIndex = 4;
            // 
            // gridKorisnik
            // 
            this.gridKorisnik.AllowUserToAddRows = false;
            this.gridKorisnik.AllowUserToDeleteRows = false;
            this.gridKorisnik.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridKorisnik.BackgroundColor = System.Drawing.Color.White;
            this.gridKorisnik.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Arial", 9.5F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridKorisnik.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.gridKorisnik.EnableHeadersVisualStyles = false;
            this.gridKorisnik.Location = new System.Drawing.Point(20, 305);
            this.gridKorisnik.Name = "gridKorisnik";
            this.gridKorisnik.ReadOnly = true;
            this.gridKorisnik.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridKorisnik.Size = new System.Drawing.Size(930, 240);
            this.gridKorisnik.TabIndex = 5;
            // 
            // tabSobe
            // 
            this.tabSobe.BackColor = System.Drawing.Color.White;
            this.tabSobe.Controls.Add(this.grpUnosS);
            this.tabSobe.Controls.Add(this.grpIzmS);
            this.tabSobe.Controls.Add(this.grpBrisS);
            this.tabSobe.Controls.Add(this.btnPrikazS);
            this.tabSobe.Controls.Add(this.lblSoba);
            this.tabSobe.Controls.Add(this.gridSoba);
            this.tabSobe.Location = new System.Drawing.Point(4, 25);
            this.tabSobe.Name = "tabSobe";
            this.tabSobe.Size = new System.Drawing.Size(1032, 561);
            this.tabSobe.TabIndex = 1;
            this.tabSobe.Text = "Sobe";
            // 
            // grpUnosS
            // 
            this.grpUnosS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.grpUnosS.Controls.Add(this.lblKlasa);
            this.grpUnosS.Controls.Add(this.txtKlasa);
            this.grpUnosS.Controls.Add(this.lblPrima);
            this.grpUnosS.Controls.Add(this.txtPrima);
            this.grpUnosS.Controls.Add(this.btnUnosS);
            this.grpUnosS.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.grpUnosS.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.grpUnosS.Location = new System.Drawing.Point(20, 18);
            this.grpUnosS.Name = "grpUnosS";
            this.grpUnosS.Size = new System.Drawing.Size(270, 160);
            this.grpUnosS.TabIndex = 0;
            this.grpUnosS.TabStop = false;
            this.grpUnosS.Text = "Unos sobe";
            // 
            // lblKlasa
            // 
            this.lblKlasa.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKlasa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblKlasa.Location = new System.Drawing.Point(20, 35);
            this.lblKlasa.Name = "lblKlasa";
            this.lblKlasa.Size = new System.Drawing.Size(110, 20);
            this.lblKlasa.TabIndex = 0;
            this.lblKlasa.Text = "Klasa:";
            // 
            // txtKlasa
            // 
            this.txtKlasa.Location = new System.Drawing.Point(136, 32);
            this.txtKlasa.Name = "txtKlasa";
            this.txtKlasa.Size = new System.Drawing.Size(119, 21);
            this.txtKlasa.TabIndex = 1;
            // 
            // lblPrima
            // 
            this.lblPrima.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPrima.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblPrima.Location = new System.Drawing.Point(20, 72);
            this.lblPrima.Name = "lblPrima";
            this.lblPrima.Size = new System.Drawing.Size(110, 20);
            this.lblPrima.TabIndex = 2;
            this.lblPrima.Text = "Prima:";
            // 
            // txtPrima
            // 
            this.txtPrima.Location = new System.Drawing.Point(136, 69);
            this.txtPrima.Name = "txtPrima";
            this.txtPrima.Size = new System.Drawing.Size(119, 21);
            this.txtPrima.TabIndex = 3;
            // 
            // btnUnosS
            // 
            this.btnUnosS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnUnosS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUnosS.ForeColor = System.Drawing.Color.White;
            this.btnUnosS.Location = new System.Drawing.Point(110, 108);
            this.btnUnosS.Name = "btnUnosS";
            this.btnUnosS.Size = new System.Drawing.Size(135, 32);
            this.btnUnosS.TabIndex = 4;
            this.btnUnosS.Text = "Unesi sobu";
            this.btnUnosS.UseVisualStyleBackColor = false;
            this.btnUnosS.Click += new System.EventHandler(this.btnUnosSoba_Click);
            // 
            // grpIzmS
            // 
            this.grpIzmS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.grpIzmS.Controls.Add(this.lblIzmSobaID);
            this.grpIzmS.Controls.Add(this.txtIzmenaSobaID);
            this.grpIzmS.Controls.Add(this.lblIzmKlasa);
            this.grpIzmS.Controls.Add(this.txtIzmenaKlasa);
            this.grpIzmS.Controls.Add(this.lblIzmPrima);
            this.grpIzmS.Controls.Add(this.txtIzmenaPrima);
            this.grpIzmS.Controls.Add(this.btnIzmS);
            this.grpIzmS.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.grpIzmS.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.grpIzmS.Location = new System.Drawing.Point(310, 18);
            this.grpIzmS.Name = "grpIzmS";
            this.grpIzmS.Size = new System.Drawing.Size(320, 200);
            this.grpIzmS.TabIndex = 1;
            this.grpIzmS.TabStop = false;
            this.grpIzmS.Text = "Izmena sobe";
            // 
            // lblIzmSobaID
            // 
            this.lblIzmSobaID.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblIzmSobaID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblIzmSobaID.Location = new System.Drawing.Point(20, 35);
            this.lblIzmSobaID.Name = "lblIzmSobaID";
            this.lblIzmSobaID.Size = new System.Drawing.Size(110, 20);
            this.lblIzmSobaID.TabIndex = 0;
            this.lblIzmSobaID.Text = "ID sobe:";
            // 
            // txtIzmenaSobaID
            // 
            this.txtIzmenaSobaID.Location = new System.Drawing.Point(135, 32);
            this.txtIzmenaSobaID.Name = "txtIzmenaSobaID";
            this.txtIzmenaSobaID.Size = new System.Drawing.Size(145, 21);
            this.txtIzmenaSobaID.TabIndex = 1;
            // 
            // lblIzmKlasa
            // 
            this.lblIzmKlasa.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblIzmKlasa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblIzmKlasa.Location = new System.Drawing.Point(20, 72);
            this.lblIzmKlasa.Name = "lblIzmKlasa";
            this.lblIzmKlasa.Size = new System.Drawing.Size(110, 20);
            this.lblIzmKlasa.TabIndex = 2;
            this.lblIzmKlasa.Text = "Nova klasa:";
            // 
            // txtIzmenaKlasa
            // 
            this.txtIzmenaKlasa.Location = new System.Drawing.Point(135, 69);
            this.txtIzmenaKlasa.Name = "txtIzmenaKlasa";
            this.txtIzmenaKlasa.Size = new System.Drawing.Size(145, 21);
            this.txtIzmenaKlasa.TabIndex = 3;
            // 
            // lblIzmPrima
            // 
            this.lblIzmPrima.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblIzmPrima.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblIzmPrima.Location = new System.Drawing.Point(20, 109);
            this.lblIzmPrima.Name = "lblIzmPrima";
            this.lblIzmPrima.Size = new System.Drawing.Size(115, 20);
            this.lblIzmPrima.TabIndex = 4;
            this.lblIzmPrima.Text = "Novi kapacitet:";
            // 
            // txtIzmenaPrima
            // 
            this.txtIzmenaPrima.Location = new System.Drawing.Point(135, 106);
            this.txtIzmenaPrima.Name = "txtIzmenaPrima";
            this.txtIzmenaPrima.Size = new System.Drawing.Size(145, 21);
            this.txtIzmenaPrima.TabIndex = 5;
            // 
            // btnIzmS
            // 
            this.btnIzmS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnIzmS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIzmS.ForeColor = System.Drawing.Color.White;
            this.btnIzmS.Location = new System.Drawing.Point(135, 145);
            this.btnIzmS.Name = "btnIzmS";
            this.btnIzmS.Size = new System.Drawing.Size(135, 32);
            this.btnIzmS.TabIndex = 6;
            this.btnIzmS.Text = "Izmeni sobu";
            this.btnIzmS.UseVisualStyleBackColor = false;
            this.btnIzmS.Click += new System.EventHandler(this.btnIzmenaSoba_Click);
            // 
            // grpBrisS
            // 
            this.grpBrisS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(247)))), ((int)(((byte)(247)))));
            this.grpBrisS.Controls.Add(this.lblBrisSobaID);
            this.grpBrisS.Controls.Add(this.txtBrisanjeSobaID);
            this.grpBrisS.Controls.Add(this.btnBrisS);
            this.grpBrisS.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.grpBrisS.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.grpBrisS.Location = new System.Drawing.Point(650, 18);
            this.grpBrisS.Name = "grpBrisS";
            this.grpBrisS.Size = new System.Drawing.Size(300, 150);
            this.grpBrisS.TabIndex = 2;
            this.grpBrisS.TabStop = false;
            this.grpBrisS.Text = "Brisanje sobe";
            // 
            // lblBrisSobaID
            // 
            this.lblBrisSobaID.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBrisSobaID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblBrisSobaID.Location = new System.Drawing.Point(20, 35);
            this.lblBrisSobaID.Name = "lblBrisSobaID";
            this.lblBrisSobaID.Size = new System.Drawing.Size(110, 20);
            this.lblBrisSobaID.TabIndex = 0;
            this.lblBrisSobaID.Text = "ID sobe:";
            // 
            // txtBrisanjeSobaID
            // 
            this.txtBrisanjeSobaID.Location = new System.Drawing.Point(150, 32);
            this.txtBrisanjeSobaID.Name = "txtBrisanjeSobaID";
            this.txtBrisanjeSobaID.Size = new System.Drawing.Size(130, 21);
            this.txtBrisanjeSobaID.TabIndex = 1;
            // 
            // btnBrisS
            // 
            this.btnBrisS.BackColor = System.Drawing.Color.Firebrick;
            this.btnBrisS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrisS.ForeColor = System.Drawing.Color.White;
            this.btnBrisS.Location = new System.Drawing.Point(135, 75);
            this.btnBrisS.Name = "btnBrisS";
            this.btnBrisS.Size = new System.Drawing.Size(135, 32);
            this.btnBrisS.TabIndex = 2;
            this.btnBrisS.Text = "Obriši sobu";
            this.btnBrisS.UseVisualStyleBackColor = false;
            this.btnBrisS.Click += new System.EventHandler(this.btnBrisanjeSoba_Click);
            // 
            // btnPrikazS
            // 
            this.btnPrikazS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnPrikazS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrikazS.ForeColor = System.Drawing.Color.White;
            this.btnPrikazS.Location = new System.Drawing.Point(20, 230);
            this.btnPrikazS.Name = "btnPrikazS";
            this.btnPrikazS.Size = new System.Drawing.Size(135, 32);
            this.btnPrikazS.TabIndex = 3;
            this.btnPrikazS.Text = "Prikaži sobe";
            this.btnPrikazS.UseVisualStyleBackColor = false;
            this.btnPrikazS.Click += new System.EventHandler(this.btnPrikazSoba_Click);
            // 
            // lblSoba
            // 
            this.lblSoba.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblSoba.ForeColor = System.Drawing.Color.Firebrick;
            this.lblSoba.Location = new System.Drawing.Point(20, 270);
            this.lblSoba.Name = "lblSoba";
            this.lblSoba.Size = new System.Drawing.Size(920, 25);
            this.lblSoba.TabIndex = 4;
            // 
            // gridSoba
            // 
            this.gridSoba.AllowUserToAddRows = false;
            this.gridSoba.AllowUserToDeleteRows = false;
            this.gridSoba.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridSoba.BackgroundColor = System.Drawing.Color.White;
            this.gridSoba.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Arial", 9.5F);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridSoba.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.gridSoba.EnableHeadersVisualStyles = false;
            this.gridSoba.Location = new System.Drawing.Point(20, 305);
            this.gridSoba.Name = "gridSoba";
            this.gridSoba.ReadOnly = true;
            this.gridSoba.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridSoba.Size = new System.Drawing.Size(930, 240);
            this.gridSoba.TabIndex = 5;
            // 
            // tabGosti
            // 
            this.tabGosti.BackColor = System.Drawing.Color.White;
            this.tabGosti.Controls.Add(this.grpUnosG);
            this.tabGosti.Controls.Add(this.grpIzmG);
            this.tabGosti.Controls.Add(this.grpBrisG);
            this.tabGosti.Controls.Add(this.btnPrikazG);
            this.tabGosti.Controls.Add(this.lblGost);
            this.tabGosti.Controls.Add(this.gridGost);
            this.tabGosti.Location = new System.Drawing.Point(4, 25);
            this.tabGosti.Name = "tabGosti";
            this.tabGosti.Size = new System.Drawing.Size(1032, 561);
            this.tabGosti.TabIndex = 2;
            this.tabGosti.Text = "Gosti";
            // 
            // grpUnosG
            // 
            this.grpUnosG.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.grpUnosG.Controls.Add(this.lblGostSobaID);
            this.grpUnosG.Controls.Add(this.txtGostSobaID);
            this.grpUnosG.Controls.Add(this.lblOd);
            this.grpUnosG.Controls.Add(this.txtOd);
            this.grpUnosG.Controls.Add(this.lblDo);
            this.grpUnosG.Controls.Add(this.txtDo);
            this.grpUnosG.Controls.Add(this.btnUnosG);
            this.grpUnosG.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.grpUnosG.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.grpUnosG.Location = new System.Drawing.Point(20, 18);
            this.grpUnosG.Name = "grpUnosG";
            this.grpUnosG.Size = new System.Drawing.Size(270, 200);
            this.grpUnosG.TabIndex = 0;
            this.grpUnosG.TabStop = false;
            this.grpUnosG.Text = "Unos gosta";
            // 
            // lblGostSobaID
            // 
            this.lblGostSobaID.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblGostSobaID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblGostSobaID.Location = new System.Drawing.Point(20, 35);
            this.lblGostSobaID.Name = "lblGostSobaID";
            this.lblGostSobaID.Size = new System.Drawing.Size(110, 20);
            this.lblGostSobaID.TabIndex = 0;
            this.lblGostSobaID.Text = "Soba ID:";
            // 
            // txtGostSobaID
            // 
            this.txtGostSobaID.Location = new System.Drawing.Point(136, 32);
            this.txtGostSobaID.Name = "txtGostSobaID";
            this.txtGostSobaID.Size = new System.Drawing.Size(119, 21);
            this.txtGostSobaID.TabIndex = 1;
            // 
            // lblOd
            // 
            this.lblOd.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblOd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblOd.Location = new System.Drawing.Point(20, 72);
            this.lblOd.Name = "lblOd";
            this.lblOd.Size = new System.Drawing.Size(110, 20);
            this.lblOd.TabIndex = 2;
            this.lblOd.Text = "Datum od:";
            // 
            // txtOd
            // 
            this.txtOd.Location = new System.Drawing.Point(136, 69);
            this.txtOd.Name = "txtOd";
            this.txtOd.Size = new System.Drawing.Size(119, 21);
            this.txtOd.TabIndex = 3;
            // 
            // lblDo
            // 
            this.lblDo.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblDo.Location = new System.Drawing.Point(20, 109);
            this.lblDo.Name = "lblDo";
            this.lblDo.Size = new System.Drawing.Size(110, 20);
            this.lblDo.TabIndex = 4;
            this.lblDo.Text = "Datum do:";
            // 
            // txtDo
            // 
            this.txtDo.Location = new System.Drawing.Point(136, 106);
            this.txtDo.Name = "txtDo";
            this.txtDo.Size = new System.Drawing.Size(119, 21);
            this.txtDo.TabIndex = 5;
            // 
            // btnUnosG
            // 
            this.btnUnosG.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnUnosG.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUnosG.ForeColor = System.Drawing.Color.White;
            this.btnUnosG.Location = new System.Drawing.Point(110, 145);
            this.btnUnosG.Name = "btnUnosG";
            this.btnUnosG.Size = new System.Drawing.Size(135, 32);
            this.btnUnosG.TabIndex = 6;
            this.btnUnosG.Text = "Unesi gosta";
            this.btnUnosG.UseVisualStyleBackColor = false;
            this.btnUnosG.Click += new System.EventHandler(this.btnUnosGost_Click);
            // 
            // grpIzmG
            // 
            this.grpIzmG.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.grpIzmG.Controls.Add(this.lblIzmGostID);
            this.grpIzmG.Controls.Add(this.txtIzmenaGostID);
            this.grpIzmG.Controls.Add(this.lblIzmGostSobaID);
            this.grpIzmG.Controls.Add(this.txtIzmenaGostSobaID);
            this.grpIzmG.Controls.Add(this.lblIzmOd);
            this.grpIzmG.Controls.Add(this.txtIzmenaOd);
            this.grpIzmG.Controls.Add(this.lblIzmDo);
            this.grpIzmG.Controls.Add(this.txtIzmenaDo);
            this.grpIzmG.Controls.Add(this.btnIzmG);
            this.grpIzmG.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.grpIzmG.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.grpIzmG.Location = new System.Drawing.Point(310, 18);
            this.grpIzmG.Name = "grpIzmG";
            this.grpIzmG.Size = new System.Drawing.Size(340, 240);
            this.grpIzmG.TabIndex = 1;
            this.grpIzmG.TabStop = false;
            this.grpIzmG.Text = "Izmena gosta";
            // 
            // lblIzmGostID
            // 
            this.lblIzmGostID.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblIzmGostID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblIzmGostID.Location = new System.Drawing.Point(20, 35);
            this.lblIzmGostID.Name = "lblIzmGostID";
            this.lblIzmGostID.Size = new System.Drawing.Size(110, 20);
            this.lblIzmGostID.TabIndex = 0;
            this.lblIzmGostID.Text = "Gost ID:";
            // 
            // txtIzmenaGostID
            // 
            this.txtIzmenaGostID.Location = new System.Drawing.Point(150, 32);
            this.txtIzmenaGostID.Name = "txtIzmenaGostID";
            this.txtIzmenaGostID.Size = new System.Drawing.Size(145, 21);
            this.txtIzmenaGostID.TabIndex = 1;
            // 
            // lblIzmGostSobaID
            // 
            this.lblIzmGostSobaID.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblIzmGostSobaID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblIzmGostSobaID.Location = new System.Drawing.Point(20, 72);
            this.lblIzmGostSobaID.Name = "lblIzmGostSobaID";
            this.lblIzmGostSobaID.Size = new System.Drawing.Size(120, 20);
            this.lblIzmGostSobaID.TabIndex = 2;
            this.lblIzmGostSobaID.Text = "Novi Soba ID:";
            // 
            // txtIzmenaGostSobaID
            // 
            this.txtIzmenaGostSobaID.Location = new System.Drawing.Point(150, 69);
            this.txtIzmenaGostSobaID.Name = "txtIzmenaGostSobaID";
            this.txtIzmenaGostSobaID.Size = new System.Drawing.Size(145, 21);
            this.txtIzmenaGostSobaID.TabIndex = 3;
            // 
            // lblIzmOd
            // 
            this.lblIzmOd.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblIzmOd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblIzmOd.Location = new System.Drawing.Point(20, 109);
            this.lblIzmOd.Name = "lblIzmOd";
            this.lblIzmOd.Size = new System.Drawing.Size(120, 20);
            this.lblIzmOd.TabIndex = 4;
            this.lblIzmOd.Text = "Novi datum od:";
            // 
            // txtIzmenaOd
            // 
            this.txtIzmenaOd.Location = new System.Drawing.Point(150, 106);
            this.txtIzmenaOd.Name = "txtIzmenaOd";
            this.txtIzmenaOd.Size = new System.Drawing.Size(145, 21);
            this.txtIzmenaOd.TabIndex = 5;
            // 
            // lblIzmDo
            // 
            this.lblIzmDo.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblIzmDo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblIzmDo.Location = new System.Drawing.Point(20, 146);
            this.lblIzmDo.Name = "lblIzmDo";
            this.lblIzmDo.Size = new System.Drawing.Size(120, 20);
            this.lblIzmDo.TabIndex = 6;
            this.lblIzmDo.Text = "Novi datum do:";
            // 
            // txtIzmenaDo
            // 
            this.txtIzmenaDo.Location = new System.Drawing.Point(150, 143);
            this.txtIzmenaDo.Name = "txtIzmenaDo";
            this.txtIzmenaDo.Size = new System.Drawing.Size(145, 21);
            this.txtIzmenaDo.TabIndex = 7;
            // 
            // btnIzmG
            // 
            this.btnIzmG.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnIzmG.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIzmG.ForeColor = System.Drawing.Color.White;
            this.btnIzmG.Location = new System.Drawing.Point(150, 185);
            this.btnIzmG.Name = "btnIzmG";
            this.btnIzmG.Size = new System.Drawing.Size(135, 32);
            this.btnIzmG.TabIndex = 8;
            this.btnIzmG.Text = "Izmeni gosta";
            this.btnIzmG.UseVisualStyleBackColor = false;
            this.btnIzmG.Click += new System.EventHandler(this.btnIzmenaGost_Click);
            // 
            // grpBrisG
            // 
            this.grpBrisG.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(247)))), ((int)(((byte)(247)))));
            this.grpBrisG.Controls.Add(this.lblBrisGostID);
            this.grpBrisG.Controls.Add(this.txtBrisanjeGostID);
            this.grpBrisG.Controls.Add(this.btnBrisG);
            this.grpBrisG.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.grpBrisG.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.grpBrisG.Location = new System.Drawing.Point(670, 18);
            this.grpBrisG.Name = "grpBrisG";
            this.grpBrisG.Size = new System.Drawing.Size(280, 150);
            this.grpBrisG.TabIndex = 2;
            this.grpBrisG.TabStop = false;
            this.grpBrisG.Text = "Brisanje gosta";
            // 
            // lblBrisGostID
            // 
            this.lblBrisGostID.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBrisGostID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblBrisGostID.Location = new System.Drawing.Point(20, 35);
            this.lblBrisGostID.Name = "lblBrisGostID";
            this.lblBrisGostID.Size = new System.Drawing.Size(110, 20);
            this.lblBrisGostID.TabIndex = 0;
            this.lblBrisGostID.Text = "Gost ID:";
            // 
            // txtBrisanjeGostID
            // 
            this.txtBrisanjeGostID.Location = new System.Drawing.Point(136, 32);
            this.txtBrisanjeGostID.Name = "txtBrisanjeGostID";
            this.txtBrisanjeGostID.Size = new System.Drawing.Size(129, 21);
            this.txtBrisanjeGostID.TabIndex = 1;
            // 
            // btnBrisG
            // 
            this.btnBrisG.BackColor = System.Drawing.Color.Firebrick;
            this.btnBrisG.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrisG.ForeColor = System.Drawing.Color.White;
            this.btnBrisG.Location = new System.Drawing.Point(120, 75);
            this.btnBrisG.Name = "btnBrisG";
            this.btnBrisG.Size = new System.Drawing.Size(135, 32);
            this.btnBrisG.TabIndex = 2;
            this.btnBrisG.Text = "Obriši gosta";
            this.btnBrisG.UseVisualStyleBackColor = false;
            this.btnBrisG.Click += new System.EventHandler(this.btnBrisanjeGost_Click);
            // 
            // btnPrikazG
            // 
            this.btnPrikazG.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnPrikazG.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrikazG.ForeColor = System.Drawing.Color.White;
            this.btnPrikazG.Location = new System.Drawing.Point(20, 270);
            this.btnPrikazG.Name = "btnPrikazG";
            this.btnPrikazG.Size = new System.Drawing.Size(135, 32);
            this.btnPrikazG.TabIndex = 3;
            this.btnPrikazG.Text = "Prikaži goste";
            this.btnPrikazG.UseVisualStyleBackColor = false;
            this.btnPrikazG.Click += new System.EventHandler(this.btnPrikazGost_Click);
            // 
            // lblGost
            // 
            this.lblGost.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblGost.ForeColor = System.Drawing.Color.Firebrick;
            this.lblGost.Location = new System.Drawing.Point(20, 310);
            this.lblGost.Name = "lblGost";
            this.lblGost.Size = new System.Drawing.Size(920, 25);
            this.lblGost.TabIndex = 4;
            // 
            // gridGost
            // 
            this.gridGost.AllowUserToAddRows = false;
            this.gridGost.AllowUserToDeleteRows = false;
            this.gridGost.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridGost.BackgroundColor = System.Drawing.Color.White;
            this.gridGost.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Arial", 9.5F);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridGost.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.gridGost.EnableHeadersVisualStyles = false;
            this.gridGost.Location = new System.Drawing.Point(20, 345);
            this.gridGost.Name = "gridGost";
            this.gridGost.ReadOnly = true;
            this.gridGost.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridGost.Size = new System.Drawing.Size(930, 200);
            this.gridGost.TabIndex = 5;
            // 
            // tabSlobodne
            // 
            this.tabSlobodne.BackColor = System.Drawing.Color.White;
            this.tabSlobodne.Controls.Add(this.grpSlob);
            this.tabSlobodne.Controls.Add(this.lblSlobodne);
            this.tabSlobodne.Controls.Add(this.gridSlobodne);
            this.tabSlobodne.Location = new System.Drawing.Point(4, 25);
            this.tabSlobodne.Name = "tabSlobodne";
            this.tabSlobodne.Size = new System.Drawing.Size(1032, 561);
            this.tabSlobodne.TabIndex = 3;
            this.tabSlobodne.Text = "Slobodne sobe";
            // 
            // grpSlob
            // 
            this.grpSlob.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.grpSlob.Controls.Add(this.lblOdFilter);
            this.grpSlob.Controls.Add(this.txtOdFilter);
            this.grpSlob.Controls.Add(this.lblDoFilter);
            this.grpSlob.Controls.Add(this.txtDoFilter);
            this.grpSlob.Controls.Add(this.btnPrikazSl);
            this.grpSlob.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.grpSlob.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.grpSlob.Location = new System.Drawing.Point(20, 18);
            this.grpSlob.Name = "grpSlob";
            this.grpSlob.Size = new System.Drawing.Size(330, 165);
            this.grpSlob.TabIndex = 0;
            this.grpSlob.TabStop = false;
            this.grpSlob.Text = "Pretraga slobodnih soba";
            // 
            // lblOdFilter
            // 
            this.lblOdFilter.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblOdFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblOdFilter.Location = new System.Drawing.Point(20, 35);
            this.lblOdFilter.Name = "lblOdFilter";
            this.lblOdFilter.Size = new System.Drawing.Size(110, 20);
            this.lblOdFilter.TabIndex = 0;
            this.lblOdFilter.Text = "Datum od:";
            // 
            // txtOdFilter
            // 
            this.txtOdFilter.Location = new System.Drawing.Point(136, 32);
            this.txtOdFilter.Name = "txtOdFilter";
            this.txtOdFilter.Size = new System.Drawing.Size(129, 21);
            this.txtOdFilter.TabIndex = 1;
            // 
            // lblDoFilter
            // 
            this.lblDoFilter.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDoFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblDoFilter.Location = new System.Drawing.Point(20, 72);
            this.lblDoFilter.Name = "lblDoFilter";
            this.lblDoFilter.Size = new System.Drawing.Size(110, 20);
            this.lblDoFilter.TabIndex = 2;
            this.lblDoFilter.Text = "Datum do:";
            // 
            // txtDoFilter
            // 
            this.txtDoFilter.Location = new System.Drawing.Point(136, 69);
            this.txtDoFilter.Name = "txtDoFilter";
            this.txtDoFilter.Size = new System.Drawing.Size(129, 21);
            this.txtDoFilter.TabIndex = 3;
            // 
            // btnPrikazSl
            // 
            this.btnPrikazSl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnPrikazSl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrikazSl.ForeColor = System.Drawing.Color.White;
            this.btnPrikazSl.Location = new System.Drawing.Point(120, 108);
            this.btnPrikazSl.Name = "btnPrikazSl";
            this.btnPrikazSl.Size = new System.Drawing.Size(135, 32);
            this.btnPrikazSl.TabIndex = 4;
            this.btnPrikazSl.Text = "Prikaži slobodne";
            this.btnPrikazSl.UseVisualStyleBackColor = false;
            this.btnPrikazSl.Click += new System.EventHandler(this.btnFiltrirajSobe_Click);
            // 
            // lblSlobodne
            // 
            this.lblSlobodne.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblSlobodne.ForeColor = System.Drawing.Color.Firebrick;
            this.lblSlobodne.Location = new System.Drawing.Point(20, 205);
            this.lblSlobodne.Name = "lblSlobodne";
            this.lblSlobodne.Size = new System.Drawing.Size(920, 25);
            this.lblSlobodne.TabIndex = 1;
            // 
            // gridSlobodne
            // 
            this.gridSlobodne.AllowUserToAddRows = false;
            this.gridSlobodne.AllowUserToDeleteRows = false;
            this.gridSlobodne.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridSlobodne.BackgroundColor = System.Drawing.Color.White;
            this.gridSlobodne.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Arial", 9.5F);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridSlobodne.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.gridSlobodne.EnableHeadersVisualStyles = false;
            this.gridSlobodne.Location = new System.Drawing.Point(20, 245);
            this.gridSlobodne.Name = "gridSlobodne";
            this.gridSlobodne.ReadOnly = true;
            this.gridSlobodne.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridSlobodne.Size = new System.Drawing.Size(930, 300);
            this.gridSlobodne.TabIndex = 2;
            // 
            // tabDugovanja
            // 
            this.tabDugovanja.BackColor = System.Drawing.Color.White;
            this.tabDugovanja.Controls.Add(this.grpDugUnos);
            this.tabDugovanja.Controls.Add(this.grpDugBris);
            this.tabDugovanja.Controls.Add(this.btnPrikazD);
            this.tabDugovanja.Controls.Add(this.lblDug);
            this.tabDugovanja.Controls.Add(this.gridDug);
            this.tabDugovanja.Location = new System.Drawing.Point(4, 25);
            this.tabDugovanja.Name = "tabDugovanja";
            this.tabDugovanja.Size = new System.Drawing.Size(1032, 561);
            this.tabDugovanja.TabIndex = 4;
            this.tabDugovanja.Text = "Dugovanja";
            // 
            // grpDugUnos
            // 
            this.grpDugUnos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.grpDugUnos.Controls.Add(this.lblDugGostID);
            this.grpDugUnos.Controls.Add(this.txtDugGostID);
            this.grpDugUnos.Controls.Add(this.lblOtplaceno);
            this.grpDugUnos.Controls.Add(this.txtOtplaceno);
            this.grpDugUnos.Controls.Add(this.btnUnosD);
            this.grpDugUnos.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.grpDugUnos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.grpDugUnos.Location = new System.Drawing.Point(20, 18);
            this.grpDugUnos.Name = "grpDugUnos";
            this.grpDugUnos.Size = new System.Drawing.Size(290, 165);
            this.grpDugUnos.TabIndex = 0;
            this.grpDugUnos.TabStop = false;
            this.grpDugUnos.Text = "Unos uplate";
            // 
            // lblDugGostID
            // 
            this.lblDugGostID.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDugGostID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblDugGostID.Location = new System.Drawing.Point(20, 35);
            this.lblDugGostID.Name = "lblDugGostID";
            this.lblDugGostID.Size = new System.Drawing.Size(110, 20);
            this.lblDugGostID.TabIndex = 0;
            this.lblDugGostID.Text = "Gost ID:";
            // 
            // txtDugGostID
            // 
            this.txtDugGostID.Location = new System.Drawing.Point(136, 32);
            this.txtDugGostID.Name = "txtDugGostID";
            this.txtDugGostID.Size = new System.Drawing.Size(129, 21);
            this.txtDugGostID.TabIndex = 1;
            // 
            // lblOtplaceno
            // 
            this.lblOtplaceno.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblOtplaceno.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblOtplaceno.Location = new System.Drawing.Point(20, 73);
            this.lblOtplaceno.Name = "lblOtplaceno";
            this.lblOtplaceno.Size = new System.Drawing.Size(110, 20);
            this.lblOtplaceno.TabIndex = 2;
            this.lblOtplaceno.Text = "Uplaćeno:";
            // 
            // txtOtplaceno
            // 
            this.txtOtplaceno.Location = new System.Drawing.Point(136, 69);
            this.txtOtplaceno.Name = "txtOtplaceno";
            this.txtOtplaceno.Size = new System.Drawing.Size(129, 21);
            this.txtOtplaceno.TabIndex = 3;
            // 
            // btnUnosD
            // 
            this.btnUnosD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnUnosD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUnosD.ForeColor = System.Drawing.Color.White;
            this.btnUnosD.Location = new System.Drawing.Point(120, 108);
            this.btnUnosD.Name = "btnUnosD";
            this.btnUnosD.Size = new System.Drawing.Size(135, 32);
            this.btnUnosD.TabIndex = 4;
            this.btnUnosD.Text = "Unesi uplatu";
            this.btnUnosD.UseVisualStyleBackColor = false;
            this.btnUnosD.Click += new System.EventHandler(this.btnUnosDug_Click);
            // 
            // grpDugBris
            // 
            this.grpDugBris.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(247)))), ((int)(((byte)(247)))));
            this.grpDugBris.Controls.Add(this.lblDugID);
            this.grpDugBris.Controls.Add(this.txtDugID);
            this.grpDugBris.Controls.Add(this.btnBrisD);
            this.grpDugBris.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.grpDugBris.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.grpDugBris.Location = new System.Drawing.Point(330, 18);
            this.grpDugBris.Name = "grpDugBris";
            this.grpDugBris.Size = new System.Drawing.Size(290, 150);
            this.grpDugBris.TabIndex = 1;
            this.grpDugBris.TabStop = false;
            this.grpDugBris.Text = "Brisanje duga";
            // 
            // lblDugID
            // 
            this.lblDugID.Font = new System.Drawing.Font("Arial", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDugID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblDugID.Location = new System.Drawing.Point(20, 35);
            this.lblDugID.Name = "lblDugID";
            this.lblDugID.Size = new System.Drawing.Size(110, 20);
            this.lblDugID.TabIndex = 0;
            this.lblDugID.Text = "Dug ID:";
            // 
            // txtDugID
            // 
            this.txtDugID.Location = new System.Drawing.Point(136, 32);
            this.txtDugID.Name = "txtDugID";
            this.txtDugID.Size = new System.Drawing.Size(129, 21);
            this.txtDugID.TabIndex = 1;
            // 
            // btnBrisD
            // 
            this.btnBrisD.BackColor = System.Drawing.Color.Firebrick;
            this.btnBrisD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrisD.ForeColor = System.Drawing.Color.White;
            this.btnBrisD.Location = new System.Drawing.Point(120, 75);
            this.btnBrisD.Name = "btnBrisD";
            this.btnBrisD.Size = new System.Drawing.Size(135, 32);
            this.btnBrisD.TabIndex = 2;
            this.btnBrisD.Text = "Obriši dug";
            this.btnBrisD.UseVisualStyleBackColor = false;
            this.btnBrisD.Click += new System.EventHandler(this.btnBrisanjeDug_Click);
            // 
            // btnPrikazD
            // 
            this.btnPrikazD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnPrikazD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrikazD.ForeColor = System.Drawing.Color.White;
            this.btnPrikazD.Location = new System.Drawing.Point(650, 35);
            this.btnPrikazD.Name = "btnPrikazD";
            this.btnPrikazD.Size = new System.Drawing.Size(135, 32);
            this.btnPrikazD.TabIndex = 2;
            this.btnPrikazD.Text = "Prikaži dugovanja";
            this.btnPrikazD.UseVisualStyleBackColor = false;
            this.btnPrikazD.Click += new System.EventHandler(this.btnPrikazDug_Click);
            // 
            // lblDug
            // 
            this.lblDug.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblDug.ForeColor = System.Drawing.Color.Firebrick;
            this.lblDug.Location = new System.Drawing.Point(20, 205);
            this.lblDug.Name = "lblDug";
            this.lblDug.Size = new System.Drawing.Size(920, 25);
            this.lblDug.TabIndex = 3;
            // 
            // gridDug
            // 
            this.gridDug.AllowUserToAddRows = false;
            this.gridDug.AllowUserToDeleteRows = false;
            this.gridDug.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridDug.BackgroundColor = System.Drawing.Color.White;
            this.gridDug.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Arial", 9.5F);
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridDug.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.gridDug.EnableHeadersVisualStyles = false;
            this.gridDug.Location = new System.Drawing.Point(20, 245);
            this.gridDug.Name = "gridDug";
            this.gridDug.ReadOnly = true;
            this.gridDug.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridDug.Size = new System.Drawing.Size(930, 300);
            this.gridDug.TabIndex = 4;
            // 
            // MainForma
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.ClientSize = new System.Drawing.Size(1080, 720);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.tabovi);
            this.Name = "MainForma";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hotel Sistem";
            this.pnlHeader.ResumeLayout(false);
            this.tabovi.ResumeLayout(false);
            this.tabKorisnici.ResumeLayout(false);
            this.grpUnosK.ResumeLayout(false);
            this.grpUnosK.PerformLayout();
            this.grpIzmK.ResumeLayout(false);
            this.grpIzmK.PerformLayout();
            this.grpBrisK.ResumeLayout(false);
            this.grpBrisK.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridKorisnik)).EndInit();
            this.tabSobe.ResumeLayout(false);
            this.grpUnosS.ResumeLayout(false);
            this.grpUnosS.PerformLayout();
            this.grpIzmS.ResumeLayout(false);
            this.grpIzmS.PerformLayout();
            this.grpBrisS.ResumeLayout(false);
            this.grpBrisS.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridSoba)).EndInit();
            this.tabGosti.ResumeLayout(false);
            this.grpUnosG.ResumeLayout(false);
            this.grpUnosG.PerformLayout();
            this.grpIzmG.ResumeLayout(false);
            this.grpIzmG.PerformLayout();
            this.grpBrisG.ResumeLayout(false);
            this.grpBrisG.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridGost)).EndInit();
            this.tabSlobodne.ResumeLayout(false);
            this.grpSlob.ResumeLayout(false);
            this.grpSlob.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridSlobodne)).EndInit();
            this.tabDugovanja.ResumeLayout(false);
            this.grpDugUnos.ResumeLayout(false);
            this.grpDugUnos.PerformLayout();
            this.grpDugBris.ResumeLayout(false);
            this.grpDugBris.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDug)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.GroupBox grpUnosK;
        private System.Windows.Forms.Label lblIme;
        private System.Windows.Forms.Label lblPassK;
        private System.Windows.Forms.Button btnUnosK;
        private System.Windows.Forms.GroupBox grpIzmK;
        private System.Windows.Forms.Label lblKID;
        private System.Windows.Forms.Label lblNovoIme;
        private System.Windows.Forms.Label lblNovPass;
        private System.Windows.Forms.Button btnIzmK;
        private System.Windows.Forms.GroupBox grpBrisK;
        private System.Windows.Forms.Label lblBrisKID;
        private System.Windows.Forms.Button btnBrisK;
        private System.Windows.Forms.Button btnPrikazK;
        private System.Windows.Forms.GroupBox grpUnosS;
        private System.Windows.Forms.Label lblKlasa;
        private System.Windows.Forms.Label lblPrima;
        private System.Windows.Forms.Button btnUnosS;
        private System.Windows.Forms.GroupBox grpIzmS;
        private System.Windows.Forms.Label lblIzmSobaID;
        private System.Windows.Forms.Label lblIzmKlasa;
        private System.Windows.Forms.Label lblIzmPrima;
        private System.Windows.Forms.Button btnIzmS;
        private System.Windows.Forms.GroupBox grpBrisS;
        private System.Windows.Forms.Label lblBrisSobaID;
        private System.Windows.Forms.Button btnBrisS;
        private System.Windows.Forms.Button btnPrikazS;
        private System.Windows.Forms.GroupBox grpUnosG;
        private System.Windows.Forms.Label lblGostSobaID;
        private System.Windows.Forms.Label lblOd;
        private System.Windows.Forms.Label lblDo;
        private System.Windows.Forms.Button btnUnosG;
        private System.Windows.Forms.GroupBox grpIzmG;
        private System.Windows.Forms.Label lblIzmGostID;
        private System.Windows.Forms.Label lblIzmGostSobaID;
        private System.Windows.Forms.Label lblIzmOd;
        private System.Windows.Forms.Label lblIzmDo;
        private System.Windows.Forms.Button btnIzmG;
        private System.Windows.Forms.GroupBox grpBrisG;
        private System.Windows.Forms.Label lblBrisGostID;
        private System.Windows.Forms.Button btnBrisG;
        private System.Windows.Forms.Button btnPrikazG;
        private System.Windows.Forms.GroupBox grpSlob;
        private System.Windows.Forms.Label lblOdFilter;
        private System.Windows.Forms.Label lblDoFilter;
        private System.Windows.Forms.Button btnPrikazSl;
        private System.Windows.Forms.GroupBox grpDugUnos;
        private System.Windows.Forms.Label lblDugGostID;
        private System.Windows.Forms.Label lblOtplaceno;
        private System.Windows.Forms.Button btnUnosD;
        private System.Windows.Forms.GroupBox grpDugBris;
        private System.Windows.Forms.Label lblDugID;
        private System.Windows.Forms.Button btnBrisD;
        private System.Windows.Forms.Button btnPrikazD;
    }
}
