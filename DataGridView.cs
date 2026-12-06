********************************************************************************
ZADATAK 3: FUDBALERI (GRUPA 3 - Tabovi, DateTimePicker, DataGridView, Pie Chart)
********************************************************************************

--- Fajl: Fudbaler.cs ---
using System;

namespace Zadatak3
{
    public class Fudbaler
    {
        public int Id { get; set; }
        public string Prezime { get; set; }
        public DateTime DatumRodjenja { get; set; }
        public string NazivKluba { get; set; }
        public double ProsecanBrojGolova { get; set; }
        public int Visina { get; set; }
        public string Pozicija { get; set; }

        public Fudbaler(int id, string prezime, DateTime datum, string klub, double golovi, int visina, string pozicija)
        {
            Id = id;
            Prezime = prezime;
            DatumRodjenja = datum;
            NazivKluba = klub;
            ProsecanBrojGolova = golovi;
            Visina = visina;
            Pozicija = pozicija;
        }
    }
}

--- Fajl: Form1.cs ---
// Potrebne kontrole:
// Tab1: txtId, txtPrezime, dtpDatum, txtKlub, txtGolovi, txtVisina, cmbPozicija, dgvFudbaleri, btnDodaj
// Tab2: rbPoPoziciji, rbNajefikasniji, numBroj, btnPrikazi, chart1

public partial class Form1 : Form
{
    List<Fudbaler> fudbaleri = new List<Fudbaler>();

    public Form1()
    {
        InitializeComponent();
        cmbPozicija.Items.AddRange(new string[] { "golman", "bek", "vezni igrač", "napadač" });
        cmbPozicija.SelectedIndex = 0;
    }

    private void OsveziPrikaz()
    {
        dgvFudbaleri.DataSource = null;
        dgvFudbaleri.DataSource = fudbaleri;
    }

    private void btnDodaj_Click(object sender, EventArgs e)
    {
        Fudbaler f = new Fudbaler(
            int.Parse(txtId.Text),
            txtPrezime.Text,
            dtpDatum.Value,
            txtKlub.Text,
            double.Parse(txtGolovi.Text),
            int.Parse(txtVisina.Text),
            cmbPozicija.SelectedItem.ToString()
        );
        fudbaleri.Add(f);
        OsveziPrikaz();
    }

    private void btnPrikazi_Click(object sender, EventArgs e)
    {
        if (fudbaleri.Count == 0)
        {
            MessageBox.Show("Lista fudbalera je prazna!");
            return;
        }

        chart1.Series.Clear();
        Series s = new Series("Statistika");
        s.ChartType = SeriesChartType.Pie;

        if (rbPoPoziciji.Checked)
        {
            string[] pozicije = { "golman", "bek", "vezni igrač", "napadač" };
            foreach (string poz in pozicije)
            {
                int broj = fudbaleri.Count(f => f.Pozicija == poz);
                if (broj > 0)
                    s.Points.AddXY(poz, broj);
            }
        }
        else if (rbNajefikasniji.Checked)
        {
            int n = (int)numBroj.Value;
            var topFudbaleri = fudbaleri.OrderByDescending(f => f.ProsecanBrojGolova).Take(n);
            foreach (var f in topFudbaleri)
            {
                s.Points.AddXY(f.Prezime, f.ProsecanBrojGolova);
            }
        }

        chart1.Series.Add(s);
    }
}
********************************************************************************
ZADATAK 4: AUTOMOBILI (GRUPA 1 - MonthCalendar, DataGridView, Izmena)
********************************************************************************

--- Fajl: Automobil.cs ---
using System;

namespace Zadatak4
{
    public class Automobil
    {
        public int Id { get; set; }
        public string Proizvodjac { get; set; }
        public string Model { get; set; }
        public DateTime DatumProizvodnje { get; set; }
        public double Cena { get; set; }
        public int BrojVrata { get; set; }
        public string TipAutomobila { get; set; }

        public Automobil(int id, string proizvodjac, string model, DateTime datum, double cena, int vrata, string tip)
        {
            Id = id;
            Proizvodjac = proizvodjac;
            Model = model;
            DatumProizvodnje = datum;
            Cena = cena;
            BrojVrata = vrata;
            TipAutomobila = tip;
        }
    }
}

--- Fajl: Form1.cs ---
// Potrebne kontrole:
// txtId, txtProizvodjac, txtModel, monthCalendar1, txtCena, txtVrata, cmbTip,
// dgvAutomobili (SelectionMode = FullRowSelect), btnDodaj, btnIzmeni

public partial class Form1 : Form
{
    List<Automobil> automobili = new List<Automobil>();

    public Form1()
    {
        InitializeComponent();
        cmbTip.Items.AddRange(new string[] { "limuzina", "hecbek", "terenac", "kupe" });
        cmbTip.SelectedIndex = 0;
        dgvAutomobili.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
    }

    private void OsveziPrikaz()
    {
        dgvAutomobili.DataSource = null;
        dgvAutomobili.DataSource = automobili;
    }

    private void btnDodaj_Click(object sender, EventArgs e)
    {
        Automobil a = new Automobil(
            int.Parse(txtId.Text),
            txtProizvodjac.Text,
            txtModel.Text,
            monthCalendar1.SelectionStart,
            double.Parse(txtCena.Text),
            int.Parse(txtVrata.Text),
            cmbTip.SelectedItem.ToString()
        );
        automobili.Add(a);
        OsveziPrikaz();
    }

    private void dgvAutomobili_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvAutomobili.SelectedRows.Count == 1)
        {
            int indeks = dgvAutomobili.SelectedRows[0].Index;
            Automobil a = automobili[indeks];

            txtId.Text = a.Id.ToString();
            txtProizvodjac.Text = a.Proizvodjac;
            txtModel.Text = a.Model;
            monthCalendar1.SetDate(a.DatumProizvodnje);
            txtCena.Text = a.Cena.ToString();
            txtVrata.Text = a.BrojVrata.ToString();
            cmbTip.SelectedItem = a.TipAutomobila;
        }
    }

    private void btnIzmeni_Click(object sender, EventArgs e)
    {
        if (dgvAutomobili.SelectedRows.Count != 1)
        {
            MessageBox.Show("Morate selektovati tačno jedan automobil!");
            return;
        }

        int indeks = dgvAutomobili.SelectedRows[0].Index;
        automobili[indeks].Id = int.Parse(txtId.Text);
        automobili[indeks].Proizvodjac = txtProizvodjac.Text;
        automobili[indeks].Model = txtModel.Text;
        automobili[indeks].DatumProizvodnje = monthCalendar1.SelectionStart;
        automobili[indeks].Cena = double.Parse(txtCena.Text);
        automobili[indeks].BrojVrata = int.Parse(txtVrata.Text);
        automobili[indeks].TipAutomobila = cmbTip.SelectedItem.ToString();

        OsveziPrikaz();
    }
}
********************************************************************************
ZADATAK 8: KURSEVI (GRUPA 2 - MaskedTextBox, DataGridView, Brisanje)
********************************************************************************

--- Fajl: Kurs.cs ---
using System;

namespace Zadatak8
{
    public class Kurs
    {
        public int Id { get; set; }
        public string NazivKursa { get; set; }
        public DateTime DatumPocetka { get; set; }
        public string PrezimeAutora { get; set; }
        public double ProsecnaOcena { get; set; }
        public int BrojPolaznika { get; set; }
        public string NivoKursa { get; set; }

        public Kurs(int id, string naziv, DateTime datum, string autor, double ocena, int polaznici, string nivo)
        {
            Id = id;
            NazivKursa = naziv;
            DatumPocetka = datum;
            PrezimeAutora = autor;
            ProsecnaOcena = ocena;
            BrojPolaznika = polaznici;
            NivoKursa = nivo;
        }
    }
}

--- Fajl: Form1.cs ---
// Potrebne kontrole:
// txtId, txtNaziv, mtxtDatum (Mask = 00/00/0000), txtAutor, txtOcena, txtPolaznici, cmbNivo,
// dgvKursevi (SelectionMode = FullRowSelect), rbObrisiSve, rbObrisiSelektovane, btnDodaj, btnObrisi

public partial class Form1 : Form
{
    List<Kurs> kursevi = new List<Kurs>();

    public Form1()
    {
        InitializeComponent();
        cmbNivo.Items.AddRange(new string[] { "početni", "srednji", "napredni", "specijalistički" });
        cmbNivo.SelectedIndex = 0;
        dgvKursevi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
    }

    private void OsveziPrikaz()
    {
        dgvKursevi.DataSource = null;
        dgvKursevi.DataSource = kursevi;
    }

    private void btnDodaj_Click(object sender, EventArgs e)
    {
        Kurs k = new Kurs(
            int.Parse(txtId.Text),
            txtNaziv.Text,
            DateTime.Parse(mtxtDatum.Text),
            txtAutor.Text,
            double.Parse(txtOcena.Text),
            int.Parse(txtPolaznici.Text),
            cmbNivo.SelectedItem.ToString()
        );
        kursevi.Add(k);
        OsveziPrikaz();
    }

    private void btnObrisi_Click(object sender, EventArgs e)
    {
        if (rbObrisiSve.Checked)
        {
            kursevi.Clear();
            OsveziPrikaz();
        }
        else if (rbObrisiSelektovane.Checked)
        {
            if (dgvKursevi.SelectedRows.Count == 0)
            {
                MessageBox.Show("Nije selektovan nijedan kurs!");
                return;
            }

            List<int> indeksiZaBrisanje = new List<int>();
            foreach (DataGridViewRow red in dgvKursevi.SelectedRows)
            {
                indeksiZaBrisanje.Add(red.Index);
            }
            indeksiZaBrisanje.Sort();

            for (int i = indeksiZaBrisanje.Count - 1; i >= 0; i--)
            {
                kursevi.RemoveAt(indeksiZaBrisanje[i]);
            }
            OsveziPrikaz();
        }
    }
}
