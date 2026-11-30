using Org.BouncyCastle.Tls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace FelvételiRendszer
{
    public partial class etteremvezeto : Form
    {

        private List<JelentkezoListaItem> jelentkezok = EtteremvezetoHelper.GetJelentkezok(Session.Etterem);

        private bool ongoingChange = false;
        private bool restoringSelection = false;
        private bool ujjelentkezo = false;

        private int? selectedJelentkezoId = null;

        private List<DolgozoAdatok> dolgozok = EtteremvezetoHelper.GetDolgozok(Session.Etterem);

        private void ListaFrissites()
        {
            lbJelentkezok.Items.Clear();

            foreach (JelentkezoListaItem jelentkezo in jelentkezok)
            {
                lbJelentkezok.Items.Add(jelentkezo);
            }
        }

        private void JelentkezoBetoltes(int id)
        {
            SelectedJelentkezo jelentkezo = EtteremvezetoHelper.GetJelentkezoData(id);

            if (jelentkezo == null)
            {
                MessageBox.Show("A jelentkező nem található.");
                return;
            }

            txtNev.Text = jelentkezo.nev ?? "";
            txtEmail.Text = jelentkezo.email ?? "";
            txtTelefonszam.Text = jelentkezo.telefonszam ?? "";
            txtMunkakor.Text = jelentkezo.munkakor ?? "";
            txtMunkaruha.Text = jelentkezo.munkaruha ?? "";
            txtBeoszthatosag.Text = jelentkezo.beoszthatosag ?? "";
            txtEgyeb.Text = jelentkezo.egyeb ?? "";

            dateJelentkezés.Value = jelentkezo.jelDatum;

            // Étterem
            if (cbEtterem.Items.Contains(jelentkezo.etterem))
            {
                cbEtterem.SelectedItem = jelentkezo.etterem;
            }
            else
            {
                cbEtterem.SelectedIndex = -1;
                cbEtterem.Text = jelentkezo.etterem ?? "";
            }

            // Interjú időpont
            if (jelentkezo.interjuIdopont.HasValue)
            {
                dateInterju.Value = jelentkezo.interjuIdopont.Value;
                dateInterju.Checked = true;
            }
            else
            {
                dateInterju.Checked = false;
            }

            // Orientáció időpont
            if (jelentkezo.orientacioIdopont.HasValue)
            {
                dateOrientacio.Value = jelentkezo.orientacioIdopont.Value;
                dateOrientacio.Checked = true;
            }
            else
            {
                dateOrientacio.Checked = false;
            }

            // Interjúztató
            if (!string.IsNullOrWhiteSpace(jelentkezo.interjuztatoSzemely) && cbInterju.Items.Contains(jelentkezo.interjuztatoSzemely))
            {
                cbInterju.SelectedItem = jelentkezo.interjuztatoSzemely;
            }
            else
            {
                cbInterju.SelectedIndex = -1;
                cbInterju.Text = "";
            }

            // Orientáló
            if (!string.IsNullOrWhiteSpace(jelentkezo.orientaloSzemely) && cbOrientacio.Items.Contains(jelentkezo.orientaloSzemely))
            {
                cbOrientacio.SelectedItem = jelentkezo.orientaloSzemely;
            }
            else
            {
                cbOrientacio.SelectedIndex = -1;
                cbOrientacio.Text = "";
            }

            // Státusz
            if (!string.IsNullOrWhiteSpace(jelentkezo.statusz) && cbStatusz.Items.Contains(jelentkezo.statusz))
            {
                cbStatusz.SelectedItem = jelentkezo.statusz;
            }
            else
            {
                cbStatusz.SelectedIndex = -1;
            }

            // Megfelelt
            if (!string.IsNullOrWhiteSpace(jelentkezo.megfelelt) && cbMegfelelt.Items.Contains(jelentkezo.megfelelt))
            {
                cbMegfelelt.SelectedItem = jelentkezo.megfelelt;
            }
            else
            {
                cbMegfelelt.SelectedIndex = -1;
            }
        }

        private void EditModeVege()
        {
            ongoingChange = false;

            btnModositas.Visible = true;
            btnUjJelentkezo.Visible = true;
            btnMentés.Visible = false;
            btnVissza.Visible = false;

            txtNev.Enabled = false;
            txtEmail.Enabled = false;
            txtTelefonszam.Enabled = false;
            txtMunkakor.Enabled = false;
            txtMunkaruha.Enabled = false;
            txtBeoszthatosag.Enabled = false;
            txtEgyeb.Enabled = false;

            dateJelentkezés.Enabled = false;
            dateInterju.Enabled = false;
            dateOrientacio.Enabled = false;

            cbEtterem.Enabled = false;
            cbStatusz.Enabled = false;
            cbMegfelelt.Enabled = false;
            cbInterju.Enabled = false;
            cbOrientacio.Enabled = false;

            lbJelentkezok.Enabled = true;
            txtKereses.Enabled = true;
        }

        private void EditMode()
        {
            ongoingChange = true;

            lbJelentkezok.Enabled = false;
            txtKereses.Enabled = false;

            btnModositas.Visible = false;
            btnUjJelentkezo.Visible = false;
            btnMentés.Visible = true;
            btnVissza.Visible = true;

            txtNev.Enabled = true;
            txtEmail.Enabled = true;
            txtTelefonszam.Enabled = true;
            txtMunkakor.Enabled = true;
            txtMunkaruha.Enabled = true;
            txtBeoszthatosag.Enabled = true;
            txtEgyeb.Enabled = true;

            dateJelentkezés.Enabled = true;
            dateInterju.Enabled = true;
            dateOrientacio.Enabled = true;

            cbInterju.Enabled = dateInterju.Checked;
            cbOrientacio.Enabled = dateOrientacio.Checked;

            cbEtterem.Enabled = true;
            cbStatusz.Enabled = true;
            cbMegfelelt.Enabled = true;
        }

        private void Üres()
        {
            txtNev.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtTelefonszam.Text = string.Empty;
            txtMunkakor.Text = string.Empty;
            txtMunkaruha.Text = string.Empty;
            txtBeoszthatosag.Text = string.Empty;
            txtEgyeb.Text = string.Empty;
            cbEtterem.SelectedItem = $"{Session.Etterem}";
            dateInterju.Checked = false;
            dateOrientacio.Checked = false;
            cbOrientacio.SelectedIndex = 0;
            cbInterju.SelectedIndex = 0;
            cbInterju.Text = string.Empty;
            cbOrientacio.Text = string.Empty;
            cbInterju.Enabled = false;
            cbOrientacio.Enabled = false;
        }

        private EmailService emailService;

        public etteremvezeto()
        {
            InitializeComponent();
            emailService = new EmailService(
                "smtp.gmail.com",
                587,
                "twixecske@gmail.com",
                "Felvételi Rendszer",
                "twixecske@gmail.com",
                "qasggbysiwtudqtv"
            );
        }

        private void textBox1_Click(object sender, EventArgs e)
        {
            txtKereses.Text= string.Empty;
        }

        private void etteremvezeto_Load(object sender, EventArgs e)
        {
            ListaFrissites();

            foreach (var item in dolgozok)
            {
                if (item.Interju==true)
                {
                    cbInterju.Items.Add(item.Nev);
                }
                if (item.Orientacio == true)
                {
                    cbOrientacio.Items.Add(item.Nev);
                }
            }
        }

        private void lbJelentkezok_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (restoringSelection) return;

            if (lbJelentkezok.SelectedIndex < 0) return;

            JelentkezoListaItem selectedItem = lbJelentkezok.SelectedItem as JelentkezoListaItem;

            if (selectedItem == null) return;

            if (ongoingChange)
            {
                MessageBox.Show("Előbb fejezd be a változtatásokat.");

                restoringSelection = true;

                for (int i = 0; i < lbJelentkezok.Items.Count; i++)
                {
                    JelentkezoListaItem item = lbJelentkezok.Items[i] as JelentkezoListaItem;

                    if (item != null && item.Id == selectedJelentkezoId)
                    {
                        lbJelentkezok.SelectedIndex = i;
                        break;
                    }
                }

                restoringSelection = false;
                return;
            }

            selectedJelentkezoId = selectedItem.Id;

            JelentkezoBetoltes(selectedItem.Id);
        }

        private void txtKereses_TextChanged(object sender, EventArgs e)
        {
            if (ongoingChange) return;

            string keresettSzoveg = txtKereses.Text.Trim();

            lbJelentkezok.Items.Clear();

            foreach (JelentkezoListaItem jelentkezo in jelentkezok)
            {
                if (string.IsNullOrEmpty(keresettSzoveg) || jelentkezo.Nev.IndexOf(keresettSzoveg, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    lbJelentkezok.Items.Add(jelentkezo);
                }
            }

        }

        private void dateInterju_ValueChanged(object sender, EventArgs e)
        {
            cbInterju.Enabled = ongoingChange && dateInterju.Checked;
        }

        private void dateOrientacio_ValueChanged(object sender, EventArgs e)
        {
            cbOrientacio.Enabled = ongoingChange && dateOrientacio.Checked;
        }

        private void btnModositas_Click(object sender, EventArgs e)
        {
            if (!selectedJelentkezoId.HasValue)
            {
                MessageBox.Show("Először válassz ki egy jelentkezőt.");
                return;
            }

            EditMode();
        }

        private async void  btnMentés_Click(object sender, EventArgs e)
        {
            if (!ujjelentkezo)
            {
                if (!selectedJelentkezoId.HasValue)
                {
                    MessageBox.Show("Nincs kiválasztott jelentkező.");
                    return;
                }
            }

            if (cbEtterem.SelectedItem == null)
            {
                MessageBox.Show("Válassz ki egy éttermet.");
                return;
            }

            if (txtNev.Text.Trim()=="" || txtEmail.Text.Trim()=="" || txtTelefonszam.Text.Trim()=="")
            {
                MessageBox.Show("Kötelező a Név, Email és Telefonszám megadása!");
                return;
            }
            int id=0;
            if (!ujjelentkezo)
            {
                id = selectedJelentkezoId.Value;
            }
            
            string nev = txtNev.Text.Trim();
            string email = txtEmail.Text.Trim();
            string telefonszam = txtTelefonszam.Text.Trim();

            string etterem = cbEtterem.SelectedItem.ToString();

            string munkakor = txtMunkakor.Text.Trim();

            string munkaruha = txtMunkaruha.Text.Trim();

            string beoszthatosag = txtBeoszthatosag.Text.Trim();

            string egyeb = txtEgyeb.Text.Trim();

            DateTime jelentkezett = dateJelentkezés.Value.Date;

            DateTime? interjuIdopont = dateInterju.Checked ? (DateTime?)dateInterju.Value : null;

            DateTime? orientacioIdopont = dateOrientacio.Checked? (DateTime?)dateOrientacio.Value: null;

            string interjuztatoSzemely = null;

            if (dateInterju.Checked && !string.IsNullOrWhiteSpace(cbInterju.Text))
            {
                interjuztatoSzemely = cbInterju.Text;
            }

            string orientaloSzemely = null;

            if (dateOrientacio.Checked && !string.IsNullOrWhiteSpace(cbOrientacio.Text))
            {
                orientaloSzemely = cbOrientacio.Text;
            }

            string megfelelt = null;

            if (cbMegfelelt.SelectedIndex >= 0)
            {
                megfelelt = cbMegfelelt.SelectedItem.ToString();
            }

            string statusz = null;

            if (cbStatusz.SelectedIndex >= 0)
            {
                statusz = cbStatusz.SelectedItem.ToString();
            }

            bool interjuEmail = false;
            bool orientacioEmail = false;

            if (!ujjelentkezo)
            {
                var visszatoltes = jelentkezok.Where(x => x.Id == selectedJelentkezoId);
                DateTime? interjuIdopontAlap = null;
                DateTime? orientacioIdopontAlap = null;
                foreach (var item in visszatoltes)
                {
                    interjuIdopontAlap = item.interjuIdopont;
                    orientacioIdopontAlap = item.orientacioIdopont;
                }
                if (interjuIdopontAlap!=interjuIdopont && interjuIdopont.HasValue)
                {
                    /*TEST ALATT KIKAPCSOLVA
                    interjuEmail = true;
                    TEST ALATT KIKAPCSOLVA*/
                }
                if (orientacioIdopontAlap!=orientacioIdopont && orientacioIdopont.HasValue)
                {
                    /*TEST ALATT KIKAPCSOLVA
                    orientacioEmail = true;
                    TEST ALATT KIKAPCSOLVA*/
                }
            }

            if (ujjelentkezo)
            {
                if (statusz==null)
                {
                    MessageBox.Show("A státuszt ki kell választani");
                    return;
                }
                statusz = "Jelentkezett";
                /*Még meg kell csinálni, miután megvannak a státuszok*/
                try
                {
                    EtteremvezetoHelper.UjJelentkezo(
                            nev,
                            email,
                            telefonszam,
                            etterem,
                            munkakor,
                            munkaruha,
                            beoszthatosag,
                            egyeb,
                            jelentkezett,
                            interjuIdopont,
                            orientacioIdopont,
                            interjuztatoSzemely,
                            orientaloSzemely,
                            megfelelt,
                            statusz);

                    MessageBox.Show("Sikeres adatmentés.");

                    EditModeVege();

                    jelentkezok = EtteremvezetoHelper.GetJelentkezok(Session.Etterem);

                    txtKereses.Text = "";

                    ListaFrissites();

                    // Keressük vissza ugyanazt az embert
                    JelentkezoListaItem item = lbJelentkezok.Items[lbJelentkezok.Items.Count - 1] as JelentkezoListaItem;
                    lbJelentkezok.SelectedIndex = lbJelentkezok.Items.Count - 1;
                    ujjelentkezo = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hiba történt az adatmentés során:\r\n" + ex.Message);
                }
            }
            else
            {
                try
                {
                    int affectedRows =
                        EtteremvezetoHelper.Adatmentés(
                            id,
                            nev,
                            email,
                            telefonszam,
                            etterem,
                            munkakor,
                            munkaruha,
                            beoszthatosag,
                            egyeb,
                            jelentkezett,
                            interjuIdopont,
                            orientacioIdopont,
                            interjuztatoSzemely,
                            orientaloSzemely,
                            megfelelt,
                            statusz);

                    if (affectedRows != 1)
                    {
                        MessageBox.Show("Az adatmentés sikertelen. " + "Módosított sorok: " + affectedRows);
                        return;
                    }

                    MessageBox.Show("Sikeres adatmentés.");

                    if (interjuEmail)
                    {
                        await emailService.EmailKuldesAsync(
                            email,
                            nev,
                            "Interjú Időpont",
                            "Kedves " + nev + "!\r\n\r\n" +
                            "Az Interjú időpontja: " +
                            interjuIdopont.Value.ToString("yyyy.MM.dd HH:mm") +
                            "\r\n\r\nÜdvözlettel,\r\nFelvételi Rendszer"
                        );
                    }
                    if (orientacioEmail)
                    {
                        await emailService.EmailKuldesAsync(
                            email,
                            nev,
                            "Orientáció Időpont",
                            "Kedves " + nev + "!\r\n\r\n" +
                            "Az Orientáció időpontja: " +
                            orientacioIdopont.Value.ToString("yyyy.MM.dd HH:mm") +
                            "\r\n\r\nÜdvözlettel,\r\nFelvételi Rendszer"
                        );
                    }

                    EditModeVege();

                    jelentkezok = EtteremvezetoHelper.GetJelentkezok(Session.Etterem);

                    txtKereses.Text = "";

                    ListaFrissites();

                    // Keressük vissza ugyanazt az embert
                    for (int i = 0; i < lbJelentkezok.Items.Count; i++)
                    {
                        JelentkezoListaItem item = lbJelentkezok.Items[i] as JelentkezoListaItem;

                        if (item != null && item.Id == id)
                        {
                            lbJelentkezok.SelectedIndex = i;
                            break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hiba történt az adatmentés során:\r\n" + ex.Message);
                }
            }
        }

        private void btnVissza_Click(object sender, EventArgs e)
        {
            if (ujjelentkezo)
            {
                lbJelentkezok.Items.Remove("Új Jelentkező");
            }
            EditModeVege();
            ujjelentkezo = false;
            Üres();

            if (selectedJelentkezoId.HasValue)
            {
                JelentkezoBetoltes(selectedJelentkezoId.Value);
            }
        }

        private void btnUjJelentkezo_Click(object sender, EventArgs e)
        {
            EditMode();
            ujjelentkezo = true;

            lbJelentkezok.Items.Add("Új Jelentkező");
            lbJelentkezok.SelectedItem = "Új Jelentkező";

            Üres();
        }
    }
}
