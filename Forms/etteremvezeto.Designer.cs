namespace FelvételiRendszer
{
    partial class etteremvezeto
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txtKereses = new System.Windows.Forms.TextBox();
            this.lbJelentkezok = new System.Windows.Forms.ListBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lbTeendok = new System.Windows.Forms.ListBox();
            this.btnEtteremKezeles = new System.Windows.Forms.Button();
            this.btnFiokKezeles = new System.Windows.Forms.Button();
            this.txtNev = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtTelefonszam = new System.Windows.Forms.TextBox();
            this.txtMunkakor = new System.Windows.Forms.TextBox();
            this.txtMunkaruha = new System.Windows.Forms.TextBox();
            this.txtEgyeb = new System.Windows.Forms.TextBox();
            this.txtBeoszthatosag = new System.Windows.Forms.TextBox();
            this.cbStatusz = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.cbMegfelelt = new System.Windows.Forms.ComboBox();
            this.dateInterju = new System.Windows.Forms.DateTimePicker();
            this.dateOrientacio = new System.Windows.Forms.DateTimePicker();
            this.label14 = new System.Windows.Forms.Label();
            this.cbOrientacio = new System.Windows.Forms.ComboBox();
            this.btnUjJelentkezo = new System.Windows.Forms.Button();
            this.dateJelentkezés = new System.Windows.Forms.DateTimePicker();
            this.btnModositas = new System.Windows.Forms.Button();
            this.btnMentés = new System.Windows.Forms.Button();
            this.btnVissza = new System.Windows.Forms.Button();
            this.cbInterju = new System.Windows.Forms.ComboBox();
            this.cbEtterem = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label1.Location = new System.Drawing.Point(149, 70);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(141, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Jelentkezők";
            // 
            // txtKereses
            // 
            this.txtKereses.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtKereses.Location = new System.Drawing.Point(89, 102);
            this.txtKereses.Name = "txtKereses";
            this.txtKereses.Size = new System.Drawing.Size(255, 24);
            this.txtKereses.TabIndex = 1;
            this.txtKereses.Text = "Keresés";
            this.txtKereses.Click += new System.EventHandler(this.textBox1_Click);
            this.txtKereses.TextChanged += new System.EventHandler(this.txtKereses_TextChanged);
            // 
            // lbJelentkezok
            // 
            this.lbJelentkezok.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lbJelentkezok.FormattingEnabled = true;
            this.lbJelentkezok.ItemHeight = 18;
            this.lbJelentkezok.Location = new System.Drawing.Point(89, 128);
            this.lbJelentkezok.Name = "lbJelentkezok";
            this.lbJelentkezok.Size = new System.Drawing.Size(255, 544);
            this.lbJelentkezok.TabIndex = 2;
            this.lbJelentkezok.SelectedIndexChanged += new System.EventHandler(this.lbJelentkezok_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label2.Location = new System.Drawing.Point(1643, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(110, 29);
            this.label2.TabIndex = 3;
            this.label2.Text = "Teendők";
            // 
            // lbTeendok
            // 
            this.lbTeendok.FormattingEnabled = true;
            this.lbTeendok.Location = new System.Drawing.Point(1556, 102);
            this.lbTeendok.Name = "lbTeendok";
            this.lbTeendok.Size = new System.Drawing.Size(274, 836);
            this.lbTeendok.TabIndex = 4;
            // 
            // btnEtteremKezeles
            // 
            this.btnEtteremKezeles.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnEtteremKezeles.Location = new System.Drawing.Point(89, 903);
            this.btnEtteremKezeles.Name = "btnEtteremKezeles";
            this.btnEtteremKezeles.Size = new System.Drawing.Size(132, 35);
            this.btnEtteremKezeles.TabIndex = 5;
            this.btnEtteremKezeles.Text = "Étterem kezelése";
            this.btnEtteremKezeles.UseVisualStyleBackColor = true;
            // 
            // btnFiokKezeles
            // 
            this.btnFiokKezeles.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnFiokKezeles.Location = new System.Drawing.Point(245, 903);
            this.btnFiokKezeles.Name = "btnFiokKezeles";
            this.btnFiokKezeles.Size = new System.Drawing.Size(132, 35);
            this.btnFiokKezeles.TabIndex = 5;
            this.btnFiokKezeles.Text = "Fiók kezelése";
            this.btnFiokKezeles.UseVisualStyleBackColor = true;
            // 
            // txtNev
            // 
            this.txtNev.Enabled = false;
            this.txtNev.Location = new System.Drawing.Point(547, 128);
            this.txtNev.Name = "txtNev";
            this.txtNev.Size = new System.Drawing.Size(200, 20);
            this.txtNev.TabIndex = 6;
            // 
            // txtEmail
            // 
            this.txtEmail.Enabled = false;
            this.txtEmail.Location = new System.Drawing.Point(850, 128);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(200, 20);
            this.txtEmail.TabIndex = 7;
            // 
            // txtTelefonszam
            // 
            this.txtTelefonszam.Enabled = false;
            this.txtTelefonszam.Location = new System.Drawing.Point(1153, 128);
            this.txtTelefonszam.Name = "txtTelefonszam";
            this.txtTelefonszam.Size = new System.Drawing.Size(200, 20);
            this.txtTelefonszam.TabIndex = 8;
            // 
            // txtMunkakor
            // 
            this.txtMunkakor.Enabled = false;
            this.txtMunkakor.Location = new System.Drawing.Point(1153, 205);
            this.txtMunkakor.Name = "txtMunkakor";
            this.txtMunkakor.Size = new System.Drawing.Size(200, 20);
            this.txtMunkakor.TabIndex = 12;
            // 
            // txtMunkaruha
            // 
            this.txtMunkaruha.Enabled = false;
            this.txtMunkaruha.Location = new System.Drawing.Point(1153, 282);
            this.txtMunkaruha.Name = "txtMunkaruha";
            this.txtMunkaruha.Size = new System.Drawing.Size(200, 20);
            this.txtMunkaruha.TabIndex = 14;
            // 
            // txtEgyeb
            // 
            this.txtEgyeb.Enabled = false;
            this.txtEgyeb.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtEgyeb.Location = new System.Drawing.Point(1153, 436);
            this.txtEgyeb.Multiline = true;
            this.txtEgyeb.Name = "txtEgyeb";
            this.txtEgyeb.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtEgyeb.Size = new System.Drawing.Size(200, 242);
            this.txtEgyeb.TabIndex = 18;
            // 
            // txtBeoszthatosag
            // 
            this.txtBeoszthatosag.Enabled = false;
            this.txtBeoszthatosag.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtBeoszthatosag.Location = new System.Drawing.Point(547, 436);
            this.txtBeoszthatosag.Multiline = true;
            this.txtBeoszthatosag.Name = "txtBeoszthatosag";
            this.txtBeoszthatosag.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtBeoszthatosag.Size = new System.Drawing.Size(200, 242);
            this.txtBeoszthatosag.TabIndex = 19;
            // 
            // cbStatusz
            // 
            this.cbStatusz.Enabled = false;
            this.cbStatusz.FormattingEnabled = true;
            this.cbStatusz.Location = new System.Drawing.Point(850, 436);
            this.cbStatusz.Name = "cbStatusz";
            this.cbStatusz.Size = new System.Drawing.Size(200, 21);
            this.cbStatusz.TabIndex = 20;
            this.cbStatusz.Text = "Státusz";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(544, 112);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(27, 13);
            this.label3.TabIndex = 21;
            this.label3.Text = "Név";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(847, 112);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(32, 13);
            this.label4.TabIndex = 22;
            this.label4.Text = "Email";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(1150, 112);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 13);
            this.label5.TabIndex = 23;
            this.label5.Text = "Telefonszám";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(544, 189);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(110, 13);
            this.label6.TabIndex = 24;
            this.label6.Text = "Jelentkezés Időpontja";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(847, 189);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(43, 13);
            this.label7.TabIndex = 25;
            this.label7.Text = "Étterem";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(1150, 189);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(55, 13);
            this.label8.TabIndex = 26;
            this.label8.Text = "Munkakör";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(544, 266);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(82, 13);
            this.label9.TabIndex = 27;
            this.label9.Text = "Interjú időpontja";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(847, 266);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(109, 13);
            this.label10.TabIndex = 28;
            this.label10.Text = "Interjút Tartó Személy";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(1150, 266);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(61, 13);
            this.label11.TabIndex = 29;
            this.label11.Text = "Munkaruha";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(544, 343);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(102, 13);
            this.label12.TabIndex = 30;
            this.label12.Text = "Orientáció Időpontja";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(847, 343);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(91, 13);
            this.label13.TabIndex = 31;
            this.label13.Text = "Orientáló Személy";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(544, 420);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(77, 13);
            this.label15.TabIndex = 33;
            this.label15.Text = "Beoszthatóság";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(1150, 420);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(37, 13);
            this.label16.TabIndex = 34;
            this.label16.Text = "Egyéb";
            // 
            // cbMegfelelt
            // 
            this.cbMegfelelt.Enabled = false;
            this.cbMegfelelt.FormattingEnabled = true;
            this.cbMegfelelt.Location = new System.Drawing.Point(1153, 359);
            this.cbMegfelelt.Name = "cbMegfelelt";
            this.cbMegfelelt.Size = new System.Drawing.Size(200, 21);
            this.cbMegfelelt.TabIndex = 35;
            this.cbMegfelelt.Text = "Megfelelt";
            // 
            // dateInterju
            // 
            this.dateInterju.Checked = false;
            this.dateInterju.CustomFormat = "     yyyy.MM.dd     HH:mm";
            this.dateInterju.Enabled = false;
            this.dateInterju.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateInterju.Location = new System.Drawing.Point(547, 282);
            this.dateInterju.Name = "dateInterju";
            this.dateInterju.ShowCheckBox = true;
            this.dateInterju.Size = new System.Drawing.Size(200, 20);
            this.dateInterju.TabIndex = 36;
            this.dateInterju.ValueChanged += new System.EventHandler(this.dateInterju_ValueChanged);
            // 
            // dateOrientacio
            // 
            this.dateOrientacio.Checked = false;
            this.dateOrientacio.CustomFormat = "     yyyy.MM.dd     HH:mm     ";
            this.dateOrientacio.Enabled = false;
            this.dateOrientacio.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateOrientacio.Location = new System.Drawing.Point(547, 360);
            this.dateOrientacio.Name = "dateOrientacio";
            this.dateOrientacio.ShowCheckBox = true;
            this.dateOrientacio.Size = new System.Drawing.Size(200, 20);
            this.dateOrientacio.TabIndex = 37;
            this.dateOrientacio.ValueChanged += new System.EventHandler(this.dateOrientacio_ValueChanged);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(1150, 343);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(50, 13);
            this.label14.TabIndex = 38;
            this.label14.Text = "Megfelelt";
            // 
            // cbOrientacio
            // 
            this.cbOrientacio.Enabled = false;
            this.cbOrientacio.FormattingEnabled = true;
            this.cbOrientacio.Location = new System.Drawing.Point(850, 360);
            this.cbOrientacio.Name = "cbOrientacio";
            this.cbOrientacio.Size = new System.Drawing.Size(200, 21);
            this.cbOrientacio.TabIndex = 40;
            this.cbOrientacio.Text = "Orientáló Személy";
            // 
            // btnUjJelentkezo
            // 
            this.btnUjJelentkezo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnUjJelentkezo.Location = new System.Drawing.Point(1397, 903);
            this.btnUjJelentkezo.Name = "btnUjJelentkezo";
            this.btnUjJelentkezo.Size = new System.Drawing.Size(132, 35);
            this.btnUjJelentkezo.TabIndex = 41;
            this.btnUjJelentkezo.Text = "Új Jelentkező";
            this.btnUjJelentkezo.UseVisualStyleBackColor = true;
            // 
            // dateJelentkezés
            // 
            this.dateJelentkezés.Enabled = false;
            this.dateJelentkezés.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateJelentkezés.Location = new System.Drawing.Point(547, 204);
            this.dateJelentkezés.Name = "dateJelentkezés";
            this.dateJelentkezés.Size = new System.Drawing.Size(200, 20);
            this.dateJelentkezés.TabIndex = 42;
            // 
            // btnModositas
            // 
            this.btnModositas.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnModositas.Location = new System.Drawing.Point(1397, 848);
            this.btnModositas.Name = "btnModositas";
            this.btnModositas.Size = new System.Drawing.Size(132, 35);
            this.btnModositas.TabIndex = 41;
            this.btnModositas.Text = "Módosítás";
            this.btnModositas.UseVisualStyleBackColor = true;
            this.btnModositas.Click += new System.EventHandler(this.btnModositas_Click);
            // 
            // btnMentés
            // 
            this.btnMentés.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnMentés.Location = new System.Drawing.Point(1249, 848);
            this.btnMentés.Name = "btnMentés";
            this.btnMentés.Size = new System.Drawing.Size(132, 35);
            this.btnMentés.TabIndex = 43;
            this.btnMentés.Text = "Mentés";
            this.btnMentés.UseVisualStyleBackColor = true;
            this.btnMentés.Visible = false;
            this.btnMentés.Click += new System.EventHandler(this.btnMentés_Click);
            // 
            // btnVissza
            // 
            this.btnVissza.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnVissza.Location = new System.Drawing.Point(1397, 848);
            this.btnVissza.Name = "btnVissza";
            this.btnVissza.Size = new System.Drawing.Size(132, 35);
            this.btnVissza.TabIndex = 44;
            this.btnVissza.Text = "Vissza";
            this.btnVissza.UseVisualStyleBackColor = true;
            this.btnVissza.Visible = false;
            this.btnVissza.Click += new System.EventHandler(this.btnVissza_Click);
            // 
            // cbInterju
            // 
            this.cbInterju.Enabled = false;
            this.cbInterju.FormattingEnabled = true;
            this.cbInterju.Location = new System.Drawing.Point(850, 285);
            this.cbInterju.Name = "cbInterju";
            this.cbInterju.Size = new System.Drawing.Size(200, 21);
            this.cbInterju.TabIndex = 40;
            this.cbInterju.Text = "Interjút Tartó Személy";
            // 
            // cbEtterem
            // 
            this.cbEtterem.Enabled = false;
            this.cbEtterem.FormattingEnabled = true;
            this.cbEtterem.Items.AddRange(new object[] {
            "F1",
            "F2",
            "F3",
            "Siófok",
            "Velence"});
            this.cbEtterem.Location = new System.Drawing.Point(850, 207);
            this.cbEtterem.Name = "cbEtterem";
            this.cbEtterem.Size = new System.Drawing.Size(200, 21);
            this.cbEtterem.TabIndex = 45;
            this.cbEtterem.Text = "Étterem";
            // 
            // etteremvezeto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1904, 1041);
            this.Controls.Add(this.cbEtterem);
            this.Controls.Add(this.btnVissza);
            this.Controls.Add(this.btnMentés);
            this.Controls.Add(this.dateJelentkezés);
            this.Controls.Add(this.btnModositas);
            this.Controls.Add(this.btnUjJelentkezo);
            this.Controls.Add(this.cbInterju);
            this.Controls.Add(this.cbOrientacio);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.dateOrientacio);
            this.Controls.Add(this.dateInterju);
            this.Controls.Add(this.cbMegfelelt);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cbStatusz);
            this.Controls.Add(this.txtBeoszthatosag);
            this.Controls.Add(this.txtEgyeb);
            this.Controls.Add(this.txtMunkaruha);
            this.Controls.Add(this.txtMunkakor);
            this.Controls.Add(this.txtTelefonszam);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtNev);
            this.Controls.Add(this.btnFiokKezeles);
            this.Controls.Add(this.btnEtteremKezeles);
            this.Controls.Add(this.lbTeendok);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbJelentkezok);
            this.Controls.Add(this.txtKereses);
            this.Controls.Add(this.label1);
            this.Name = "etteremvezeto";
            this.Text = "etteremvezeto";
            this.Load += new System.EventHandler(this.etteremvezeto_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtKereses;
        private System.Windows.Forms.ListBox lbJelentkezok;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListBox lbTeendok;
        private System.Windows.Forms.Button btnEtteremKezeles;
        private System.Windows.Forms.Button btnFiokKezeles;
        private System.Windows.Forms.TextBox txtNev;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtTelefonszam;
        private System.Windows.Forms.TextBox txtMunkakor;
        private System.Windows.Forms.TextBox txtMunkaruha;
        private System.Windows.Forms.TextBox txtEgyeb;
        private System.Windows.Forms.TextBox txtBeoszthatosag;
        private System.Windows.Forms.ComboBox cbStatusz;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.ComboBox cbMegfelelt;
        private System.Windows.Forms.DateTimePicker dateInterju;
        private System.Windows.Forms.DateTimePicker dateOrientacio;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.ComboBox cbOrientacio;
        private System.Windows.Forms.Button btnUjJelentkezo;
        private System.Windows.Forms.DateTimePicker dateJelentkezés;
        private System.Windows.Forms.Button btnModositas;
        private System.Windows.Forms.Button btnMentés;
        private System.Windows.Forms.Button btnVissza;
        private System.Windows.Forms.ComboBox cbInterju;
        private System.Windows.Forms.ComboBox cbEtterem;
    }
}