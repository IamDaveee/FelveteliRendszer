using FelvételiRendszer.Data;
using FelvételiRendszer.Helpers;
using FelvételiRendszer.Models;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FelvételiRendszer
{
    public partial class Bejelentkezes : Form
    {
        public Bejelentkezes()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string loginText = txtUsername.Text;
            string password=txtPassword.Text;

            if (ValidationHelper.IsEmpty(loginText) || ValidationHelper.IsEmpty(password))
            {
                MessageBox.Show("Kérlek töltsd ki az összes mezőt!");
                return;
            }

            UserRepository userRepository = new UserRepository();

            User user = userRepository.Login(loginText, password);

            if (user == null)
            {
                MessageBox.Show("Helytelen bejeletkezési adatok");
                txtPassword.Text = "";
                return;
            }

            Session.Login(user);

            MessageBox.Show("Login successful");

            if (Session.Jogkor=="etteremvezeto")
            {
                etteremvezeto etteremvezeto = new etteremvezeto();
                etteremvezeto.FormClosed += (s, args) => this.Close();
                etteremvezeto.Show();
                this.Hide();
            }
        }

        /*******  ONLY FOR TERSTING  *******/
        /*******/
        private void btnReg_Click(object sender, EventArgs e)
        {
            string nev = textBox1.Text;
            string email = textBox2.Text;
            string jelszo = textBox3.Text;
            string telefonszam = textBox4.Text;

            UserRepository userRepository = new UserRepository();

            userRepository.RegisterUser(nev, email, jelszo, telefonszam);
            MessageBox.Show("Registration sucessful.");
        }
        /*******/
        /*******  ONLY FOR TERSTING  *******/
    }
}
