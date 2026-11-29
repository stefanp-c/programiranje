using System;

namespace SablonC
{
    public class Film
    {
        public int Id { get; set; }
        public string Naziv { get; set; }
        public string Studio { get; set; }
        public string Reziser { get; set; }
        public DateTime DatumPremijere { get; set; }
        public double Ocena { get; set; }
        public int Trajanje { get; set; }
        public string Kategorija { get; set; }

        public Film(int id, string naziv, string studio,
            string reziser, DateTime datum, double ocena,
            int trajanje, string kategorija)
        {
            Id = id;
            Naziv = naziv;
            Studio = studio;
            Reziser = reziser;
            DatumPremijere = datum;
            Ocena = ocena;
            Trajanje = trajanje;
            Kategorija = kategorija;
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace SablonC
{
    public partial class Form1 : Form
    {
        List<Film> filmovi = new List<Film>();
        int sledeciId = 1;

        public Form1()
        {
            InitializeComponent();

            cmbKategorija.Items.Add("Akcija");
            cmbKategorija.Items.Add("Drama");
            cmbKategorija.Items.Add("Komedija");
            cmbKategorija.Items.Add("Horor");

            lvFilmovi.Columns.Add("ID", 40);
            lvFilmovi.Columns.Add("Naziv", 120);
            lvFilmovi.Columns.Add("Studio", 100);
            lvFilmovi.Columns.Add("Režiser", 100);
            lvFilmovi.Columns.Add("Datum", 100);
            lvFilmovi.Columns.Add("Ocena", 70);
            lvFilmovi.Columns.Add("Trajanje", 70);
            lvFilmovi.Columns.Add("Kategorija", 100);

            nudBroj.Minimum = 1;
            nudBroj.Maximum = 100;

            rbKategorije.Checked = true;
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            Film f = new Film(
                sledeciId,
                txtNaziv.Text,
                txtStudio.Text,
                txtReziser.Text,
                dtpDatum.Value,
                double.Parse(txtOcena.Text),
                int.Parse(txtTrajanje.Text),
                cmbKategorija.Text
            );

            filmovi.Add(f);
            sledeciId++;

            PrikaziFilmove();
        }

        private void PrikaziFilmove()
        {
            lvFilmovi.Items.Clear();

            foreach (Film f in filmovi)
            {
                ListViewItem item = new ListViewItem(f.Id.ToString());

                item.SubItems.Add(f.Naziv);
                item.SubItems.Add(f.Studio);
                item.SubItems.Add(f.Reziser);
                item.SubItems.Add(f.DatumPremijere.ToShortDateString());
                item.SubItems.Add(f.Ocena.ToString());
                item.SubItems.Add(f.Trajanje.ToString());
                item.SubItems.Add(f.Kategorija);

                lvFilmovi.Items.Add(item);
            }
        }

        private void btnPrikazi_Click(object sender, EventArgs e)
        {
            if (filmovi.Count == 0)
            {
                MessageBox.Show("Lista filmova je prazna!");
                return;
            }

            chartFilmovi.Series.Clear();
            chartFilmovi.ChartAreas.Clear();

            ChartArea area = new ChartArea();
            chartFilmovi.ChartAreas.Add(area);

            Series serija = new Series();
            serija.ChartType = SeriesChartType.Column;

            chartFilmovi.Series.Add(serija);

            if (rbKategorije.Checked)
            {
                PrikazPoKategorijama();
            }
            else if (rbNajbolji.Checked)
            {
                PrikazNajboljih();
            }
            else
            {
                MessageBox.Show("Izaberite način prikaza!");
            }
        }

        private void PrikazPoKategorijama()
        {
            string[] kategorije =
            {
                "Akcija", "Drama", "Komedija", "Horor"
            };

            foreach (string kategorija in kategorije)
            {
                int broj = filmovi.Count(
                    f => f.Kategorija == kategorija
                );

                chartFilmovi.Series[0].Points.AddXY(
                    kategorija, broj
                );
            }

            chartFilmovi.Titles.Clear();
            chartFilmovi.Titles.Add("Broj filmova po kategorijama");
        }

        private void PrikazNajboljih()
        {
            int n = (int)nudBroj.Value;

            List<Film> najbolji = filmovi
                .OrderByDescending(f => f.Ocena)
                .Take(n)
                .ToList();

            foreach (Film f in najbolji)
            {
                chartFilmovi.Series[0].Points.AddXY(
                    f.Naziv, f.Ocena
                );
            }

            chartFilmovi.Titles.Clear();
            chartFilmovi.Titles.Add("Filmovi sa najvišom ocenom");
        }
    }
}
