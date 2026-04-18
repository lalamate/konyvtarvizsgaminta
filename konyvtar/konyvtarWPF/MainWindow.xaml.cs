using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using konyvtar;
using NetworkHelper;

namespace konyvtarWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Konyvek> konyveklista = new List<Konyvek>();
        List<Kategoria> kategorialista = new List<Kategoria>();

        public MainWindow()
        {
            InitializeComponent();
            adatokbetoltese();
        }

        private void adatokbetoltese()
        {
            konyveklista.Clear();
            kategorialista.Clear();
            konyveklista = Backend.GET("http://localhost:3000/konyvek").Send().As<List<Konyvek>>();
            kategorialista = Backend.GET("http://localhost:3000/kategoriak").Send().As<List<Kategoria>>();
            cbx_konyv.Items.Clear();
            foreach (var item in konyveklista)cbx_konyv.Items.Add(item.konyv_cim);
            
            cb_kat.Items.Clear();
            foreach(var item in kategorialista)cb_kat.Items.Add(item.kategoria_nev);
            cb_kat.SelectedIndex = 0;

            cb_ujev.Items.Clear();  
            for (int i = DateTime.Now.Year; i>=1000; i--) cb_ujev.Items.Add(i);
            cb_ujev.SelectedIndex = 0;

            dg.ItemsSource = konyveklista;

        }

        private void BT_hozzaad_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_ujcim.Text) || string.IsNullOrWhiteSpace(tb_ujszerzo.Text) || string.IsNullOrWhiteSpace(tb_ujoldalszam.Text) || string.IsNullOrWhiteSpace(tb_ujar.Text) || string.IsNullOrWhiteSpace(tb_ujleiras.Text))
            {
                MessageBox.Show("Minden adat kötelező!");
                return;
            }

            if (!(int.TryParse(tb_ujoldalszam.Text, out int oldalszam) && oldalszam >= 1 ))
            {
                MessageBox.Show("Az oldalszám min 1 legyen");
                return;
            }

            if (!(int.TryParse(tb_ujar.Text, out int ar) && ar > 0))
            {
                MessageBox.Show("Az ár pozitív legyen!");
                return;
            }

            

            var ujadat = new Konyv
            {
                /*SELECT `konyv_id`, `konyv_cim`, `szerzo`, `kiadas_ev`, `oldalszam`, `ar`, `leiras`, `kategoria_id` FROM `konyv` WHERE 1*/
                konyv_cim = tb_ujcim.Text,
                szerzo = tb_ujszerzo.Text,
                kiadas_ev = int.Parse(cb_ujev.SelectedItem.ToString()),
                oldalszam = oldalszam,
                ar = ar,
                leiras = tb_ujleiras.Text,                
                kategoria_id = kategorialista[cb_kat.SelectedIndex].kategoria_id
            };
            string valasz = Backend.POST("http://localhost:3000/konyvFelvitel").Body(ujadat).Send().As<string>();
            MessageBox.Show(valasz);
            MezoTorles();
            adatokbetoltese();
        }

        private void MezoTorles()
        {
            tb_ujcim.Text = "";
            tb_ujszerzo.Text = "";
            tb_ujleiras.Text = "";
            tb_ujoldalszam.Text = "";
            tb_ujar.Text = "";
        }

        private void BT_kereses_Click(object sender, RoutedEventArgs e)
        {
            var adat = new { keresett = tb_keres.Text };

            var keresettlista = Backend.POST("http://localhost:3000/konyvKereses")
                .Body(adat).Send().As<List<Konyvek>>();

            lb.ItemsSource = keresettlista.Select(x => $"{x.konyv_cim} - {x.kategoria_nev}");

        }

        private void cbx_konyv_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbx_konyv.SelectedItem == null)
            {
                return;
            }
            string cim = cbx_konyv.SelectedItem.ToString();
            Konyvek kivalasztottKonyv = konyveklista.First(x => x.konyv_cim == cim);
            tb_cim.Text = kivalasztottKonyv.konyv_cim.ToString();
            tb_szerzo.Text = kivalasztottKonyv.szerzo.ToString();
            tb_ev.Text = kivalasztottKonyv.kiadas_ev.ToString();
            tb_oldalszam.Text = kivalasztottKonyv.oldalszam.ToString();
            tb_ar.Text = kivalasztottKonyv.ar.ToString();
            tb_leiras.Text = kivalasztottKonyv.leiras.ToString();
            tb_kategoria.Text = kivalasztottKonyv.kategoria_nev.ToString();
        }

        private void dg_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dg.SelectedItem != null)
            {
                Konyvek kivalasztottKonyv = (Konyvek)dg.SelectedItem;
                tb_ujcim.Text = kivalasztottKonyv.konyv_cim.ToString();
                tb_ujszerzo.Text = kivalasztottKonyv.szerzo.ToString();
                cb_ujev.SelectedItem = kivalasztottKonyv.kiadas_ev.ToString();
                tb_ujoldalszam.Text = kivalasztottKonyv.oldalszam.ToString();
                tb_ujar.Text = kivalasztottKonyv.ar.ToString();
                tb_ujleiras.Text = kivalasztottKonyv.leiras.ToString();                
                cb_kat.SelectedItem = kivalasztottKonyv.kategoria_nev.ToString();
            }
        }

        private void BT_modositas_Click(object sender, RoutedEventArgs e)
        {
            if (dg.SelectedItem != null)
            {
                Konyvek kivalasztottKonyv = (Konyvek)dg.SelectedItem;
                if (string.IsNullOrWhiteSpace(tb_ujcim.Text) || string.IsNullOrWhiteSpace(tb_ujszerzo.Text) || string.IsNullOrWhiteSpace(tb_ujoldalszam.Text) || string.IsNullOrWhiteSpace(tb_ujar.Text) || string.IsNullOrWhiteSpace(tb_ujleiras.Text))
                {
                    MessageBox.Show("Minden adat kötelező!");
                    return;
                }

                if (!(int.TryParse(tb_ujoldalszam.Text, out int oldalszam) && oldalszam >= 1))
                {
                    MessageBox.Show("Az oldalszám min 1 legyen");
                    return;
                }

                if (!(int.TryParse(tb_ujar.Text, out int ar) && ar > 0))
                {
                    MessageBox.Show("Az ár pozitív legyen!");
                    return;
                }



                var ujadat = new Konyv
                {
                    /*SELECT `konyv_id`, `konyv_cim`, `szerzo`, `kiadas_ev`, `oldalszam`, `ar`, `leiras`, `kategoria_id` FROM `konyv` WHERE 1*/
                    konyv_cim = tb_ujcim.Text,
                    szerzo = tb_ujszerzo.Text,
                    kiadas_ev = int.Parse(cb_ujev.SelectedItem.ToString()),
                    oldalszam = oldalszam,
                    ar = ar,
                    leiras = tb_ujleiras.Text,
                    kategoria_id = kategorialista[cb_kat.SelectedIndex].kategoria_id,
                    konyv_id = kivalasztottKonyv.konyv_id
                };
                string valasz = Backend.PUT("http://localhost:3000/konyvModosit").Body(ujadat).Send().As<string>();
                MessageBox.Show(valasz);
                MezoTorles();
                adatokbetoltese();
            }
            else
            {
                MessageBox.Show("Nincs kiválasztva");
            }
        }

        private void BT_torles_Click(object sender, RoutedEventArgs e)
        {
            if (dg.SelectedItem != null)
            {
                Konyvek kivalasztottKonyv = (Konyvek)dg.SelectedItem;

                var adatTorles = new Konyvek
                {                    
                    konyv_id = kivalasztottKonyv.konyv_id
                };
                string valasz = Backend.DELETE("http://localhost:3000/konyvTorles").Body(adatTorles).Send().As<string>();
                MessageBox.Show(valasz);
                MezoTorles();
                adatokbetoltese();
            }
            else
            {
                MessageBox.Show("Nincs kiválasztva");
            }
        }
    }
}
