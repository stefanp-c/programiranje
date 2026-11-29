using System;

namespace SablonA
{
    public class Knjiga
    {
        public int Id { get; set; }
        public string Autor { get; set; }
        public string Naslov { get; set; }
        public DateTime DatumIzdavanja { get; set; }
        public double Cena { get; set; }
        public int BrojStrana { get; set; }
        public string Tip { get; set; }

        public Knjiga(int id, string autor, string naslov,
            DateTime datum, double cena, int brojStrana, string tip)
        {
            Id = id;
            Autor = autor;
            Naslov = naslov;
            DatumIzdavanja = datum;
            Cena = cena;
            BrojStrana = brojStrana;
            Tip = tip;
        }
    }
}
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SablonA
{
    public partial class Form1 : Form
    {
        List<Knjiga> knjige = new List<Knjiga>();
        int sledeciId = 1;

        public Form1()
        {
            InitializeComponent();

            cmbTip.Items.Add("Roman");
            cmbTip.Items.Add("Poezija");
            cmbTip.Items.Add("Naučna fantastika");
            cmbTip.Items.Add("Udžbenik");

            lvKnjige.Columns.Add("ID", 40);
            lvKnjige.Columns.Add("Autor", 100);
            lvKnjige.Columns.Add("Naslov", 120);
            lvKnjige.Columns.Add("Datum", 100);
            lvKnjige.Columns.Add("Cena", 70);
            lvKnjige.Columns.Add("Strane", 70);
            lvKnjige.Columns.Add("Tip", 120);

            lvKnjige.ItemSelectionChanged += lvKnjige_ItemSelectionChanged;
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            Knjiga k = new Knjiga(
                sledeciId,
                txtAutor.Text,
                txtNaslov.Text,
                mcDatum.SelectionStart,
                double.Parse(txtCena.Text),
                int.Parse(txtBrojStrana.Text),
                cmbTip.Text
            );

            knjige.Add(k);
            sledeciId++;

            PrikaziKnjige();
        }

        private void PrikaziKnjige()
        {
            lvKnjige.Items.Clear();

            foreach (Knjiga k in knjige)
            {
                ListViewItem item = new ListViewItem(k.Id.ToString());

                item.SubItems.Add(k.Autor);
                item.SubItems.Add(k.Naslov);
                item.SubItems.Add(k.DatumIzdavanja.ToShortDateString());
                item.SubItems.Add(k.Cena.ToString());
                item.SubItems.Add(k.BrojStrana.ToString());
                item.SubItems.Add(k.Tip);

                lvKnjige.Items.Add(item);
            }
        }

        private void lvKnjige_ItemSelectionChanged(object sender, EventArgs e)
        {
            if (lvKnjige.SelectedItems.Count == 1)
            {
                int id = int.Parse(lvKnjige.SelectedItems[0].Text);

                Knjiga k = knjige.Find(x => x.Id == id);

                txtAutor.Text = k.Autor;
                txtNaslov.Text = k.Naslov;
                mcDatum.SetDate(k.DatumIzdavanja);
                txtCena.Text = k.Cena.ToString();
                txtBrojStrana.Text = k.BrojStrana.ToString();
                cmbTip.Text = k.Tip;
            }
        }

        private void btnIzmeni_Click(object sender, EventArgs e)
        {
            if (lvKnjige.SelectedItems.Count != 1)
            {
                MessageBox.Show("Selektujte tačno jednu knjigu!");
                return;
            }

            int id = int.Parse(lvKnjige.SelectedItems[0].Text);

            Knjiga k = knjige.Find(x => x.Id == id);

            k.Autor = txtAutor.Text;
            k.Naslov = txtNaslov.Text;
            k.DatumIzdavanja = mcDatum.SelectionStart;
            k.Cena = double.Parse(txtCena.Text);
            k.BrojStrana = int.Parse(txtBrojStrana.Text);
            k.Tip = cmbTip.Text;

            PrikaziKnjige();
        }
    }
}
/*Podešavanje ListView kontrole:
- View = Details
- FullRowSelect = True
- GridLines = True
- MultiSelect = False
Podešavanje ComboBox kontrole:

- DropDownStyle = DropDownList

Kontrola ListView treba da ima kolone:
- ID
- Autor
- Naslov
- Datum izdavanja
- Cena
- Broj strana
- Tip*/
