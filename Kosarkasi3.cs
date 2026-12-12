using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace KosarkasiLista // Proveri da li je isti namespace kao u Kosarkas.cs
{
    public partial class Form1 : Form
    {
        // Lista košarkaša koju zadatak traži
        List<Kosarkas> kosarkasi = new List<Kosarkas>();
        int sledeciId = 1;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Ako nisi dodao pozicije kroz dizajner, ovo ih dodaje automatski:
            if (cmbPozicija.Items.Count == 0)
            {
                cmbPozicija.Items.AddRange(new string[] { "Bek", "Krilo", "Centar", "Plejmejker" });
            }
            cmbPozicija.SelectedIndex = 0;
            rbOznaceni.Checked = true;
        }

        // Pomoćna metoda za osvežavanje DataGridView-a
        private void OsveziPrikaz()
        {
            dataGridView.DataSource = null;
            dataGridView.DataSource = kosarkasi;
            dataGridView.ClearSelection();
        }

        // Pomoćna metoda za čišćenje kontrola
        private void OcistiKontrole()
        {
            tbPrezime.Clear();
            tbKlub.Clear();
            tbVisina.Clear();
            tbBrPoena.Clear();
            dtpDatumRodjenja.Value = DateTime.Now;
            if (cmbPozicija.Items.Count > 0)
                cmbPozicija.SelectedIndex = 0;
        }

        // Pomoćna metoda za validaciju unosa (baca izuzetke ako nešto nije u redu)
        private void ValidirajUnos(out string prezime, out DateTime datum, out string klub, out string pozicija, out double visina, out double poeni)
        {
            prezime = tbPrezime.Text.Trim();
            klub = tbKlub.Text.Trim();

            if (string.IsNullOrWhiteSpace(prezime))
                throw new Exception("Morate uneti prezime košarkaša.");

            if (string.IsNullOrWhiteSpace(klub))
                throw new Exception("Morate uneti klub.");

            if (cmbPozicija.SelectedItem == null)
                throw new Exception("Morate izabrati poziciju.");
            pozicija = cmbPozicija.SelectedItem.ToString();

            datum = dtpDatumRodjenja.Value.Date;
            // Provera da li ima bar 18 godina
            if (datum.AddYears(18) > DateTime.Today)
                throw new Exception("Košarkaš ne može biti mlađi od 18 godina!");

            if (!double.TryParse(tbVisina.Text.Trim(), out visina) || visina <= 0)
                throw new FormatException("Visina mora biti pozitivan broj.");

            if (!double.TryParse(tbBrPoena.Text.Trim(), out poeni) || poeni < 0)
                throw new FormatException("Broj poena mora biti pozitivan broj (ili 0).");
        }

        // 1. DUGME UNESI
        private void btnUnesi_Click(object sender, EventArgs e)
        {
            try
            {
                ValidirajUnos(out string prezime, out DateTime datum, out string klub, out string pozicija, out double visina, out double poeni);

                Kosarkas novi = new Kosarkas(sledeciId, prezime, datum, klub, pozicija, visina, poeni);
                sledeciId++; // Automatsko uvećanje ID-a za sledećeg

                kosarkasi.Add(novi);
                OsveziPrikaz();
                OcistiKontrole();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Greška pri unosu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // 2. UČITAVANJE PODATAKA U KONTROLE KADA SE SELEKTUJE RED U GRID-U
        private void dataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count == 1)
            {
                Kosarkas izabrani = (Kosarkas)dataGridView.SelectedRows[0].DataBoundItem;
                if (izabrani != null)
                {
                    tbPrezime.Text = izabrani.Prezime;
                    dtpDatumRodjenja.Value = izabrani.DatumRodjenja;
                    tbKlub.Text = izabrani.Klub;
                    cmbPozicija.SelectedItem = izabrani.Pozicija;
                    tbVisina.Text = izabrani.Visina.ToString();
                    tbBrPoena.Text = izabrani.ProsecniPoeni.ToString();
                }
            }
        }

        // 3. DUGME IZMENI
        private void btnIzmeni_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count != 1)
            {
                MessageBox.Show("Za izmenu mora biti selektovan tačno jedan košarkaš!", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                ValidirajUnos(out string prezime, out DateTime datum, out string klub, out string pozicija, out double visina, out double poeni);

                Kosarkas izabrani = (Kosarkas)dataGridView.SelectedRows[0].DataBoundItem;
                izabrani.Prezime = prezime;
                izabrani.DatumRodjenja = datum;
                izabrani.Klub = klub;
                izabrani.Pozicija = pozicija;
                izabrani.Visina = visina;
                izabrani.ProsecniPoeni = poeni;

                OsveziPrikaz();
                OcistiKontrole();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Greška pri izmeni", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // 4. DUGME OBRIŠI
        private void btnObrisi_Click(object sender, EventArgs e)
        {
            if (rbSve.Checked)
            {
                kosarkasi.Clear();
                OsveziPrikaz();
                OcistiKontrole();
            }
            else if (rbOznaceni.Checked)
            {
                if (dataGridView.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Nijedan košarkaš nije selektovan za brisanje!", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                foreach (DataGridViewRow row in dataGridView.SelectedRows)
                {
                    Kosarkas k = (Kosarkas)row.DataBoundItem;
                    kosarkasi.Remove(k);
                }

                OsveziPrikaz();
                OcistiKontrole();
            }
        }

        // 5. DUGME SAČUVAJ U FAJL
        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            saveFileDialog.InitialDirectory = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\.."));
            saveFileDialog.Filter = "Tekstualni fajlovi (*.txt)|*.txt|Svi fajlovi (*.*)|*.*";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(saveFileDialog.FileName))
                    {
                        foreach (Kosarkas k in kosarkasi)
                        {
                            sw.WriteLine(k.ZaFajl());
                        }
                    }
                    MessageBox.Show("Podaci su uspešno sačuvani!", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Greška pri čuvanju fajla: " + ex.Message, "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 6. DUGME UČITAJ IZ FAJLA (nadodaje na postojeću listu)
        private void btnUcitaj_Click(object sender, EventArgs e)
        {
            openFileDialog.InitialDirectory = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\.."));
            openFileDialog.Filter = "Tekstualni fajlovi (*.txt)|*.txt|Svi fajlovi (*.*)|*.*";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string[] linije = File.ReadAllLines(openFileDialog.FileName);
                    foreach (string linija in linije)
                    {
                        if (string.IsNullOrWhiteSpace(linija)) continue;

                        string[] delovi = linija.Split(';');
                        // Očekujemo format: Id;Prezime;Datum;Klub;Pozicija;Visina;Poeni
                        int ucitaniId = int.Parse(delovi[0]);
                        string prezime = delovi[1];
                        DateTime datum = DateTime.Parse(delovi[2]);
                        string klub = delovi[3];
                        string pozicija = delovi[4];
                        double visina = double.Parse(delovi[5]);
                        double poeni = double.Parse(delovi[6]);

                        // Osiguravamo da sledeći ID ostane jedinstven i veći od učitanih
                        if (ucitaniId >= sledeciId)
                        {
                            sledeciId = ucitaniId + 1;
                        }

                        kosarkasi.Add(new Kosarkas(ucitaniId, prezime, datum, klub, pozicija, visina, poeni));
                    }

                    OsveziPrikaz();
                    MessageBox.Show("Podaci su uspešno učitani!", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Greška pri čitanju fajla (proverite format): " + ex.Message, "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
