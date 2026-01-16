namespace PL
{
    partial class FrmAnaMenu
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnKitapAra = new Button();
            btnKitapSil = new Button();
            btnKitapEkle = new Button();
            btnKitapGuncelle = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtboxKitapID = new TextBox();
            txtboxKitapAdi = new TextBox();
            txtboxKitapISBN = new TextBox();
            cmbKategori = new ComboBox();
            cmbYazar = new ComboBox();
            numericUpDownStok = new NumericUpDown();
            numericUpDownBasımYili = new NumericUpDown();
            txtboxKategoriAdi = new TextBox();
            txtboxKategoriID = new TextBox();
            label8 = new Label();
            label9 = new Label();
            btnKategoriAra = new Button();
            btnKategoriSil = new Button();
            btnKategoriEkle = new Button();
            btnKategoriGuncelle = new Button();
            dataGridViewKategori = new DataGridView();
            dataGridViewYazar = new DataGridView();
            txtboxYazarAdi = new TextBox();
            txtboxYazarID = new TextBox();
            label10 = new Label();
            label11 = new Label();
            btnYazarAra = new Button();
            btnYazarSil = new Button();
            btnYazarEkle = new Button();
            btnYazarGüncelle = new Button();
            txtboxUyeTelefon = new TextBox();
            txtboxUyeAdSoyad = new TextBox();
            txtboxUyeID = new TextBox();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            btnUyeAra = new Button();
            txtboxUyeEmail = new TextBox();
            label15 = new Label();
            dataGridViewUye = new DataGridView();
            btnUyeSil = new Button();
            btnUyeEkle = new Button();
            btnUyeGuncelle = new Button();
            dataGridViewKitap = new DataGridView();
            cmboxaOduncUyeAdi = new ComboBox();
            cmboxaOduncKitapAdi = new ComboBox();
            label16 = new Label();
            label17 = new Label();
            dtpOduncIadeTarihi = new DateTimePicker();
            dtpOduncAlisTarihi = new DateTimePicker();
            label18 = new Label();
            label19 = new Label();
            label20 = new Label();
            txtboxOduncID = new TextBox();
            btnOduncAra = new Button();
            dataGridViewOdunc = new DataGridView();
            btnOduncAL = new Button();
            btnOduncKitapİadeEt = new Button();
            btnOduncSil = new Button();
            btnOduncGuncelle = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDownStok).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownBasımYili).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewKategori).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewYazar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewUye).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewKitap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOdunc).BeginInit();
            SuspendLayout();
            // 
            // btnKitapAra
            // 
            btnKitapAra.Location = new Point(295, 72);
            btnKitapAra.Name = "btnKitapAra";
            btnKitapAra.Size = new Size(97, 23);
            btnKitapAra.TabIndex = 11;
            btnKitapAra.Text = "Ara";
            btnKitapAra.UseVisualStyleBackColor = true;
            btnKitapAra.Click += btnKitapAra_Click;
            // 
            // btnKitapSil
            // 
            btnKitapSil.Location = new Point(242, 299);
            btnKitapSil.Name = "btnKitapSil";
            btnKitapSil.Size = new Size(97, 23);
            btnKitapSil.TabIndex = 10;
            btnKitapSil.Text = "Sil";
            btnKitapSil.UseVisualStyleBackColor = true;
            btnKitapSil.Click += btnKitapSil_Click;
            // 
            // btnKitapEkle
            // 
            btnKitapEkle.Location = new Point(125, 299);
            btnKitapEkle.Name = "btnKitapEkle";
            btnKitapEkle.Size = new Size(97, 23);
            btnKitapEkle.TabIndex = 9;
            btnKitapEkle.Text = "Ekle";
            btnKitapEkle.UseVisualStyleBackColor = true;
            btnKitapEkle.Click += btnKitapEkle_Click;
            // 
            // btnKitapGuncelle
            // 
            btnKitapGuncelle.Location = new Point(357, 299);
            btnKitapGuncelle.Name = "btnKitapGuncelle";
            btnKitapGuncelle.Size = new Size(97, 23);
            btnKitapGuncelle.TabIndex = 8;
            btnKitapGuncelle.Text = "Güncelle";
            btnKitapGuncelle.UseVisualStyleBackColor = true;
            btnKitapGuncelle.Click += btnKitapGuncelle_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(141, 75);
            label1.Name = "label1";
            label1.Size = new Size(21, 15);
            label1.TabIndex = 12;
            label1.Text = "ID:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(104, 105);
            label2.Name = "label2";
            label2.Size = new Size(58, 15);
            label2.TabIndex = 13;
            label2.Text = "Kitap Adı:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(127, 135);
            label3.Name = "label3";
            label3.Size = new Size(35, 15);
            label3.TabIndex = 14;
            label3.Text = "ISBN:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(129, 195);
            label4.Name = "label4";
            label4.Size = new Size(33, 15);
            label4.TabIndex = 15;
            label4.Text = "Stok:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(101, 165);
            label5.Name = "label5";
            label5.Size = new Size(61, 15);
            label5.TabIndex = 16;
            label5.Text = "Basım Yılı:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(108, 225);
            label6.Name = "label6";
            label6.Size = new Size(54, 15);
            label6.TabIndex = 17;
            label6.Text = "Kategori:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(125, 255);
            label7.Name = "label7";
            label7.Size = new Size(37, 15);
            label7.TabIndex = 18;
            label7.Text = "Yazar:";
            // 
            // txtboxKitapID
            // 
            txtboxKitapID.Location = new Point(179, 72);
            txtboxKitapID.Name = "txtboxKitapID";
            txtboxKitapID.Size = new Size(110, 23);
            txtboxKitapID.TabIndex = 19;
            // 
            // txtboxKitapAdi
            // 
            txtboxKitapAdi.Location = new Point(179, 102);
            txtboxKitapAdi.Name = "txtboxKitapAdi";
            txtboxKitapAdi.Size = new Size(213, 23);
            txtboxKitapAdi.TabIndex = 20;
            // 
            // txtboxKitapISBN
            // 
            txtboxKitapISBN.Location = new Point(179, 132);
            txtboxKitapISBN.Name = "txtboxKitapISBN";
            txtboxKitapISBN.Size = new Size(213, 23);
            txtboxKitapISBN.TabIndex = 21;
            // 
            // cmbKategori
            // 
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(179, 222);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(213, 23);
            cmbKategori.TabIndex = 24;
            // 
            // cmbYazar
            // 
            cmbYazar.FormattingEnabled = true;
            cmbYazar.Location = new Point(179, 252);
            cmbYazar.Name = "cmbYazar";
            cmbYazar.Size = new Size(213, 23);
            cmbYazar.TabIndex = 25;
            // 
            // numericUpDownStok
            // 
            numericUpDownStok.Location = new Point(179, 192);
            numericUpDownStok.Name = "numericUpDownStok";
            numericUpDownStok.Size = new Size(213, 23);
            numericUpDownStok.TabIndex = 29;
            // 
            // numericUpDownBasımYili
            // 
            numericUpDownBasımYili.Location = new Point(179, 162);
            numericUpDownBasımYili.Maximum = new decimal(new int[] { 2025, 0, 0, 0 });
            numericUpDownBasımYili.Name = "numericUpDownBasımYili";
            numericUpDownBasımYili.Size = new Size(213, 23);
            numericUpDownBasımYili.TabIndex = 28;
            // 
            // txtboxKategoriAdi
            // 
            txtboxKategoriAdi.Location = new Point(659, 255);
            txtboxKategoriAdi.Name = "txtboxKategoriAdi";
            txtboxKategoriAdi.Size = new Size(213, 23);
            txtboxKategoriAdi.TabIndex = 37;
            // 
            // txtboxKategoriID
            // 
            txtboxKategoriID.Location = new Point(659, 225);
            txtboxKategoriID.Name = "txtboxKategoriID";
            txtboxKategoriID.Size = new Size(110, 23);
            txtboxKategoriID.TabIndex = 36;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(568, 258);
            label8.Name = "label8";
            label8.Size = new Size(75, 15);
            label8.TabIndex = 35;
            label8.Text = "Kategori Adı:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(622, 228);
            label9.Name = "label9";
            label9.Size = new Size(21, 15);
            label9.TabIndex = 34;
            label9.Text = "ID:";
            // 
            // btnKategoriAra
            // 
            btnKategoriAra.Location = new Point(775, 225);
            btnKategoriAra.Name = "btnKategoriAra";
            btnKategoriAra.Size = new Size(97, 23);
            btnKategoriAra.TabIndex = 33;
            btnKategoriAra.Text = "Ara";
            btnKategoriAra.UseVisualStyleBackColor = true;
            btnKategoriAra.Click += btnKategoriAra_Click;
            // 
            // btnKategoriSil
            // 
            btnKategoriSil.Location = new Point(694, 297);
            btnKategoriSil.Name = "btnKategoriSil";
            btnKategoriSil.Size = new Size(97, 23);
            btnKategoriSil.TabIndex = 32;
            btnKategoriSil.Text = "Sil";
            btnKategoriSil.UseVisualStyleBackColor = true;
            btnKategoriSil.Click += btnKategoriSil_Click;
            // 
            // btnKategoriEkle
            // 
            btnKategoriEkle.Location = new Point(577, 297);
            btnKategoriEkle.Name = "btnKategoriEkle";
            btnKategoriEkle.Size = new Size(97, 23);
            btnKategoriEkle.TabIndex = 31;
            btnKategoriEkle.Text = "Ekle";
            btnKategoriEkle.UseVisualStyleBackColor = true;
            btnKategoriEkle.Click += btnKategoriEkle_Click;
            // 
            // btnKategoriGuncelle
            // 
            btnKategoriGuncelle.Location = new Point(809, 297);
            btnKategoriGuncelle.Name = "btnKategoriGuncelle";
            btnKategoriGuncelle.Size = new Size(97, 23);
            btnKategoriGuncelle.TabIndex = 30;
            btnKategoriGuncelle.Text = "Güncelle";
            btnKategoriGuncelle.UseVisualStyleBackColor = true;
            btnKategoriGuncelle.Click += btnKategoriGuncelle_Click;
            // 
            // dataGridViewKategori
            // 
            dataGridViewKategori.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewKategori.Location = new Point(577, 354);
            dataGridViewKategori.Name = "dataGridViewKategori";
            dataGridViewKategori.Size = new Size(314, 150);
            dataGridViewKategori.TabIndex = 38;
            dataGridViewKategori.CellClick += dataGridViewKategori_CellClick;
            // 
            // dataGridViewYazar
            // 
            dataGridViewYazar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewYazar.Location = new Point(977, 354);
            dataGridViewYazar.Name = "dataGridViewYazar";
            dataGridViewYazar.Size = new Size(314, 150);
            dataGridViewYazar.TabIndex = 47;
            dataGridViewYazar.CellClick += dataGridViewYazar_CellClick;
            // 
            // txtboxYazarAdi
            // 
            txtboxYazarAdi.Location = new Point(1059, 255);
            txtboxYazarAdi.Name = "txtboxYazarAdi";
            txtboxYazarAdi.Size = new Size(213, 23);
            txtboxYazarAdi.TabIndex = 46;
            // 
            // txtboxYazarID
            // 
            txtboxYazarID.Location = new Point(1059, 225);
            txtboxYazarID.Name = "txtboxYazarID";
            txtboxYazarID.Size = new Size(110, 23);
            txtboxYazarID.TabIndex = 45;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(985, 258);
            label10.Name = "label10";
            label10.Size = new Size(58, 15);
            label10.TabIndex = 44;
            label10.Text = "Yazar Adı:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(1022, 228);
            label11.Name = "label11";
            label11.Size = new Size(21, 15);
            label11.TabIndex = 43;
            label11.Text = "ID:";
            // 
            // btnYazarAra
            // 
            btnYazarAra.Location = new Point(1175, 225);
            btnYazarAra.Name = "btnYazarAra";
            btnYazarAra.Size = new Size(97, 23);
            btnYazarAra.TabIndex = 42;
            btnYazarAra.Text = "Ara";
            btnYazarAra.UseVisualStyleBackColor = true;
            btnYazarAra.Click += btnYazarAra_Click;
            // 
            // btnYazarSil
            // 
            btnYazarSil.Location = new Point(1094, 297);
            btnYazarSil.Name = "btnYazarSil";
            btnYazarSil.Size = new Size(97, 23);
            btnYazarSil.TabIndex = 41;
            btnYazarSil.Text = "Sil";
            btnYazarSil.UseVisualStyleBackColor = true;
            btnYazarSil.Click += btnYazarSil_Click;
            // 
            // btnYazarEkle
            // 
            btnYazarEkle.Location = new Point(977, 297);
            btnYazarEkle.Name = "btnYazarEkle";
            btnYazarEkle.Size = new Size(97, 23);
            btnYazarEkle.TabIndex = 40;
            btnYazarEkle.Text = "Ekle";
            btnYazarEkle.UseVisualStyleBackColor = true;
            btnYazarEkle.Click += btnYazarEkle_Click;
            // 
            // btnYazarGüncelle
            // 
            btnYazarGüncelle.Location = new Point(1209, 297);
            btnYazarGüncelle.Name = "btnYazarGüncelle";
            btnYazarGüncelle.Size = new Size(97, 23);
            btnYazarGüncelle.TabIndex = 39;
            btnYazarGüncelle.Text = "Güncelle";
            btnYazarGüncelle.UseVisualStyleBackColor = true;
            btnYazarGüncelle.Click += btnYazarGüncelle_Click;
            // 
            // txtboxUyeTelefon
            // 
            txtboxUyeTelefon.Location = new Point(1439, 226);
            txtboxUyeTelefon.Name = "txtboxUyeTelefon";
            txtboxUyeTelefon.Size = new Size(213, 23);
            txtboxUyeTelefon.TabIndex = 54;
            // 
            // txtboxUyeAdSoyad
            // 
            txtboxUyeAdSoyad.Location = new Point(1439, 197);
            txtboxUyeAdSoyad.Name = "txtboxUyeAdSoyad";
            txtboxUyeAdSoyad.Size = new Size(213, 23);
            txtboxUyeAdSoyad.TabIndex = 53;
            // 
            // txtboxUyeID
            // 
            txtboxUyeID.Location = new Point(1439, 168);
            txtboxUyeID.Name = "txtboxUyeID";
            txtboxUyeID.Size = new Size(110, 23);
            txtboxUyeID.TabIndex = 52;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(1373, 229);
            label12.Name = "label12";
            label12.Size = new Size(49, 15);
            label12.TabIndex = 51;
            label12.Text = "Telefon:";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(1340, 200);
            label13.Name = "label13";
            label13.Size = new Size(85, 15);
            label13.TabIndex = 50;
            label13.Text = "Uye Ad-Soyad:";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(1401, 171);
            label14.Name = "label14";
            label14.Size = new Size(21, 15);
            label14.TabIndex = 49;
            label14.Text = "ID:";
            // 
            // btnUyeAra
            // 
            btnUyeAra.Location = new Point(1555, 165);
            btnUyeAra.Name = "btnUyeAra";
            btnUyeAra.Size = new Size(97, 23);
            btnUyeAra.TabIndex = 48;
            btnUyeAra.Text = "Ara";
            btnUyeAra.UseVisualStyleBackColor = true;
            btnUyeAra.Click += btnUyeAra_Click;
            // 
            // txtboxUyeEmail
            // 
            txtboxUyeEmail.Location = new Point(1439, 255);
            txtboxUyeEmail.Name = "txtboxUyeEmail";
            txtboxUyeEmail.Size = new Size(213, 23);
            txtboxUyeEmail.TabIndex = 56;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(1378, 258);
            label15.Name = "label15";
            label15.Size = new Size(44, 15);
            label15.TabIndex = 55;
            label15.Text = "E-mail:";
            // 
            // dataGridViewUye
            // 
            dataGridViewUye.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewUye.Location = new Point(1394, 354);
            dataGridViewUye.Name = "dataGridViewUye";
            dataGridViewUye.Size = new Size(314, 150);
            dataGridViewUye.TabIndex = 60;
            dataGridViewUye.CellClick += dataGridViewUye_CellClick;
            // 
            // btnUyeSil
            // 
            btnUyeSil.Location = new Point(1511, 298);
            btnUyeSil.Name = "btnUyeSil";
            btnUyeSil.Size = new Size(97, 23);
            btnUyeSil.TabIndex = 59;
            btnUyeSil.Text = "Sil";
            btnUyeSil.UseVisualStyleBackColor = true;
            btnUyeSil.Click += btnUyeSil_Click;
            // 
            // btnUyeEkle
            // 
            btnUyeEkle.Location = new Point(1394, 298);
            btnUyeEkle.Name = "btnUyeEkle";
            btnUyeEkle.Size = new Size(97, 23);
            btnUyeEkle.TabIndex = 58;
            btnUyeEkle.Text = "Ekle";
            btnUyeEkle.UseVisualStyleBackColor = true;
            btnUyeEkle.Click += btnUyeEkle_Click;
            // 
            // btnUyeGuncelle
            // 
            btnUyeGuncelle.Location = new Point(1626, 298);
            btnUyeGuncelle.Name = "btnUyeGuncelle";
            btnUyeGuncelle.Size = new Size(97, 23);
            btnUyeGuncelle.TabIndex = 57;
            btnUyeGuncelle.Text = "Güncelle";
            btnUyeGuncelle.UseVisualStyleBackColor = true;
            btnUyeGuncelle.Click += btnUyeGuncelle_Click;
            // 
            // dataGridViewKitap
            // 
            dataGridViewKitap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewKitap.Location = new Point(125, 354);
            dataGridViewKitap.Name = "dataGridViewKitap";
            dataGridViewKitap.Size = new Size(314, 150);
            dataGridViewKitap.TabIndex = 61;
            dataGridViewKitap.CellClick += dataGridViewKitap_CellClick;
            // 
            // cmboxaOduncUyeAdi
            // 
            cmboxaOduncUyeAdi.FormattingEnabled = true;
            cmboxaOduncUyeAdi.Location = new Point(857, 628);
            cmboxaOduncUyeAdi.Name = "cmboxaOduncUyeAdi";
            cmboxaOduncUyeAdi.Size = new Size(221, 23);
            cmboxaOduncUyeAdi.TabIndex = 62;
            // 
            // cmboxaOduncKitapAdi
            // 
            cmboxaOduncKitapAdi.FormattingEnabled = true;
            cmboxaOduncKitapAdi.Location = new Point(857, 664);
            cmboxaOduncKitapAdi.Name = "cmboxaOduncKitapAdi";
            cmboxaOduncKitapAdi.Size = new Size(221, 23);
            cmboxaOduncKitapAdi.TabIndex = 63;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(784, 631);
            label16.Name = "label16";
            label16.Size = new Size(51, 15);
            label16.TabIndex = 64;
            label16.Text = "Uye Adı:";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(777, 672);
            label17.Name = "label17";
            label17.Size = new Size(58, 15);
            label17.TabIndex = 65;
            label17.Text = "Kitap Adı:";
            // 
            // dtpOduncIadeTarihi
            // 
            dtpOduncIadeTarihi.Location = new Point(855, 743);
            dtpOduncIadeTarihi.Name = "dtpOduncIadeTarihi";
            dtpOduncIadeTarihi.ShowCheckBox = true;
            dtpOduncIadeTarihi.Size = new Size(223, 23);
            dtpOduncIadeTarihi.TabIndex = 66;
            // 
            // dtpOduncAlisTarihi
            // 
            dtpOduncAlisTarihi.Location = new Point(855, 704);
            dtpOduncAlisTarihi.Name = "dtpOduncAlisTarihi";
            dtpOduncAlisTarihi.Size = new Size(223, 23);
            dtpOduncAlisTarihi.TabIndex = 67;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(744, 710);
            label18.Name = "label18";
            label18.Size = new Size(91, 15);
            label18.TabIndex = 68;
            label18.Text = "Kitap Alış Tarihi:";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(741, 749);
            label19.Name = "label19";
            label19.Size = new Size(94, 15);
            label19.TabIndex = 69;
            label19.Text = "Kitap İade Tarihi:";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(775, 601);
            label20.Name = "label20";
            label20.Size = new Size(60, 15);
            label20.TabIndex = 70;
            label20.Text = "Odunc ID:";
            // 
            // txtboxOduncID
            // 
            txtboxOduncID.Location = new Point(857, 593);
            txtboxOduncID.Name = "txtboxOduncID";
            txtboxOduncID.Size = new Size(140, 23);
            txtboxOduncID.TabIndex = 71;
            // 
            // btnOduncAra
            // 
            btnOduncAra.Location = new Point(1003, 592);
            btnOduncAra.Name = "btnOduncAra";
            btnOduncAra.Size = new Size(75, 23);
            btnOduncAra.TabIndex = 72;
            btnOduncAra.Text = "Ara";
            btnOduncAra.UseVisualStyleBackColor = true;
            btnOduncAra.Click += btnOduncAra_Click;
            // 
            // dataGridViewOdunc
            // 
            dataGridViewOdunc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOdunc.Location = new Point(775, 781);
            dataGridViewOdunc.Name = "dataGridViewOdunc";
            dataGridViewOdunc.Size = new Size(314, 150);
            dataGridViewOdunc.TabIndex = 73;
            dataGridViewOdunc.CellClick += dataGridViewOdunc_CellClick;
           
            // 
            // btnOduncAL
            // 
            btnOduncAL.Location = new Point(702, 958);
            btnOduncAL.Name = "btnOduncAL";
            btnOduncAL.Size = new Size(75, 23);
            btnOduncAL.TabIndex = 74;
            btnOduncAL.Text = "Kitap Al";
            btnOduncAL.UseVisualStyleBackColor = true;
            btnOduncAL.Click += btnOduncAL_Click;
            // 
            // btnOduncKitapİadeEt
            // 
            btnOduncKitapİadeEt.Location = new Point(811, 958);
            btnOduncKitapİadeEt.Name = "btnOduncKitapİadeEt";
            btnOduncKitapİadeEt.Size = new Size(93, 23);
            btnOduncKitapİadeEt.TabIndex = 75;
            btnOduncKitapİadeEt.Text = "Kitap İade Et";
            btnOduncKitapİadeEt.UseVisualStyleBackColor = true;
            btnOduncKitapİadeEt.Click += btnOduncKitapİadeEt_Click;
            // 
            // btnOduncSil
            // 
            btnOduncSil.Location = new Point(924, 958);
            btnOduncSil.Name = "btnOduncSil";
            btnOduncSil.Size = new Size(97, 23);
            btnOduncSil.TabIndex = 78;
            btnOduncSil.Text = "Sil";
            btnOduncSil.UseVisualStyleBackColor = true;
            btnOduncSil.Click += btnOduncSil_Click;
            // 
            // btnOduncGuncelle
            // 
            btnOduncGuncelle.Location = new Point(1049, 958);
            btnOduncGuncelle.Name = "btnOduncGuncelle";
            btnOduncGuncelle.Size = new Size(97, 23);
            btnOduncGuncelle.TabIndex = 76;
            btnOduncGuncelle.Text = "Güncelle";
            btnOduncGuncelle.UseVisualStyleBackColor = true;
            btnOduncGuncelle.Click += btnOduncGuncelle_Click;
            // 
            // FrmAnaMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PeachPuff;
            ClientSize = new Size(1844, 1056);
            Controls.Add(btnOduncSil);
            Controls.Add(btnOduncGuncelle);
            Controls.Add(btnOduncKitapİadeEt);
            Controls.Add(btnOduncAL);
            Controls.Add(dataGridViewOdunc);
            Controls.Add(btnOduncAra);
            Controls.Add(txtboxOduncID);
            Controls.Add(label20);
            Controls.Add(label19);
            Controls.Add(label18);
            Controls.Add(dtpOduncAlisTarihi);
            Controls.Add(dtpOduncIadeTarihi);
            Controls.Add(label17);
            Controls.Add(label16);
            Controls.Add(cmboxaOduncKitapAdi);
            Controls.Add(cmboxaOduncUyeAdi);
            Controls.Add(dataGridViewKitap);
            Controls.Add(dataGridViewUye);
            Controls.Add(btnUyeSil);
            Controls.Add(btnUyeEkle);
            Controls.Add(btnUyeGuncelle);
            Controls.Add(txtboxUyeEmail);
            Controls.Add(label15);
            Controls.Add(txtboxUyeTelefon);
            Controls.Add(txtboxUyeAdSoyad);
            Controls.Add(txtboxUyeID);
            Controls.Add(label12);
            Controls.Add(label13);
            Controls.Add(label14);
            Controls.Add(btnUyeAra);
            Controls.Add(dataGridViewYazar);
            Controls.Add(txtboxYazarAdi);
            Controls.Add(txtboxYazarID);
            Controls.Add(label10);
            Controls.Add(label11);
            Controls.Add(btnYazarAra);
            Controls.Add(btnYazarSil);
            Controls.Add(btnYazarEkle);
            Controls.Add(btnYazarGüncelle);
            Controls.Add(dataGridViewKategori);
            Controls.Add(txtboxKategoriAdi);
            Controls.Add(txtboxKategoriID);
            Controls.Add(label8);
            Controls.Add(label9);
            Controls.Add(btnKategoriAra);
            Controls.Add(btnKategoriSil);
            Controls.Add(btnKategoriEkle);
            Controls.Add(btnKategoriGuncelle);
            Controls.Add(numericUpDownStok);
            Controls.Add(numericUpDownBasımYili);
            Controls.Add(cmbYazar);
            Controls.Add(cmbKategori);
            Controls.Add(txtboxKitapISBN);
            Controls.Add(txtboxKitapAdi);
            Controls.Add(txtboxKitapID);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnKitapAra);
            Controls.Add(btnKitapSil);
            Controls.Add(btnKitapEkle);
            Controls.Add(btnKitapGuncelle);
            Name = "FrmAnaMenu";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpDownStok).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownBasımYili).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewKategori).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewYazar).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewUye).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewKitap).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOdunc).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnKitapAra;
        private Button btnKitapSil;
        private Button btnKitapEkle;
        private Button btnKitapGuncelle;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtboxKitapID;
        private TextBox txtboxKitapAdi;
        private TextBox txtboxKitapISBN;
        private ComboBox cmbKategori;
        private ComboBox cmbYazar;
        private NumericUpDown numericUpDownStok;
        private NumericUpDown numericUpDownBasımYili;
        private TextBox txtboxKategoriAdi;
        private TextBox txtboxKategoriID;
        private Label label8;
        private Label label9;
        private Button btnKategoriAra;
        private Button btnKategoriSil;
        private Button btnKategoriEkle;
        private Button btnKategoriGuncelle;
        private DataGridView dataGridViewKategori;
        private DataGridView dataGridViewYazar;
        private TextBox txtboxYazarAdi;
        private TextBox txtboxYazarID;
        private Label label10;
        private Label label11;
        private Button btnYazarAra;
        private Button btnYazarSil;
        private Button btnYazarEkle;
        private Button btnYazarGüncelle;
        private TextBox txtboxUyeTelefon;
        private TextBox txtboxUyeAdSoyad;
        private TextBox txtboxUyeID;
        private Label label12;
        private Label label13;
        private Label label14;
        private Button btnUyeAra;
        private TextBox txtboxUyeEmail;
        private Label label15;
        private DataGridView dataGridViewUye;
        private Button btnUyeSil;
        private Button btnUyeEkle;
        private Button btnUyeGuncelle;
        private DataGridView dataGridViewKitap;
        private ComboBox cmboxaOduncUyeAdi;
        private ComboBox cmboxaOduncKitapAdi;
        private Label label16;
        private Label label17;
        private DateTimePicker dtpOduncIadeTarihi;
        private DateTimePicker dtpOduncAlisTarihi;
        private Label label18;
        private Label label19;
        private Label label20;
        private TextBox txtboxOduncID;
        private Button btnOduncAra;
        private DataGridView dataGridViewOdunc;
        private Button btnOduncAL;
        private Button btnOduncKitapİadeEt;
        private Button btnOduncSil;
        private Button btnOduncGuncelle;
    }
}
