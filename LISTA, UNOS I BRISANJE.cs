using System;

namespace SablonB
{
    public class Student
    {
        public int Id { get; set; }
        public string Prezime { get; set; }
        public DateTime DatumRodjenja { get; set; }
        public string Fakultet { get; set; }
        public double Ocena { get; set; }
        public string Indeks { get; set; }
        public string Godina { get; set; }

        public Student(int id, string prezime, DateTime datum,
            string fakultet, double ocena, string indeks, string godina)
        {
            Id = id;
            Prezime = prezime;
            DatumRodjenja = datum;
            Fakultet = fakultet;
            Ocena = ocena;
            Indeks = indeks;
            Godina = godina;
        }
    }
}
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SablonB
{
    public partial class Form1 : Form
    {
        List<Student> studenti = new List<Student>();
        int sledeciId = 1;

        public Form1()
        {
            InitializeComponent();

            cmbGodina.Items.Add("Prva");
            cmbGodina.Items.Add("Druga");
            cmbGodina.Items.Add("Treća");
            cmbGodina.Items.Add("Četvrta");

            lvStudenti.Columns.Add("ID", 40);
            lvStudenti.Columns.Add("Prezime", 100);
            lvStudenti.Columns.Add("Datum", 100);
            lvStudenti.Columns.Add("Fakultet", 120);
            lvStudenti.Columns.Add("Ocena", 70);
            lvStudenti.Columns.Add("Indeks", 100);
            lvStudenti.Columns.Add("Godina", 80);
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            Student s = new Student(
                sledeciId,
                txtPrezime.Text,
                DateTime.Parse(mtxtDatum.Text),
                txtFakultet.Text,
                double.Parse(txtOcena.Text),
                txtIndeks.Text,
                cmbGodina.Text
            );

            studenti.Add(s);
            sledeciId++;

            PrikaziStudente();
        }

        private void PrikaziStudente()
        {
            lvStudenti.Items.Clear();

            foreach (Student s in studenti)
            {
                ListViewItem item = new ListViewItem(s.Id.ToString());

                item.SubItems.Add(s.Prezime);
                item.SubItems.Add(s.DatumRodjenja.ToShortDateString());
                item.SubItems.Add(s.Fakultet);
                item.SubItems.Add(s.Ocena.ToString());
                item.SubItems.Add(s.Indeks);
                item.SubItems.Add(s.Godina);

                lvStudenti.Items.Add(item);
            }
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            if (rbSve.Checked)
            {
                studenti.Clear();
            }
            else if (rbSelektovane.Checked)
            {
                if (lvStudenti.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Selektujte studente koje želite da obrišete!");
                    return;
                }

                foreach (ListViewItem item in lvStudenti.SelectedItems)
                {
                    int id = int.Parse(item.Text);

                    Student s = studenti.Find(x => x.Id == id);

                    studenti.Remove(s);
                }
            }
            else
            {
                MessageBox.Show("Izaberite način brisanja!");
                return;
            }

            PrikaziStudente();
        }
    }
}
/*Podešavanje MaskedTextBox:

- Mask = 00.00.0000*/
