using BLL.Services.KategoriServices;
using BLL.Services.KitapServices;
using BLL.Services.OduncServices;
using BLL.Services.UyeServices;
using BLL.Services.YazarServices;
using Model.Entities;

namespace PL
{
    public partial class FrmAnaMenu : Form
    {
        private readonly IKitapServices _kitapServices;
        private readonly IYazarServices _yazarServices;
        private readonly IKategoriServices _kategoriServices;
        private readonly IUyeServices _uyeServices;
        private readonly IOduncServices _oduncServices;

        // Constructor: Gerekli servislerin Dependency Injection ile sýnýfa dahil edilmesi
        public FrmAnaMenu(IKitapServices kitapServices, IYazarServices yazarServices, IKategoriServices kategoriServices, IUyeServices uyeServices, IOduncServices oduncServices)
        {
            _kitapServices = kitapServices;
            _yazarServices = yazarServices;
            _kategoriServices = kategoriServices;
            _uyeServices = uyeServices;
            _oduncServices = oduncServices;

            InitializeComponent();
        }

        // Form açýldýðýnda ComboBox'larýn veritabanýndan dolmasýný saðlar
        private void Form1_Load(object sender, EventArgs e)
        {
            cmbKategori.DisplayMember = "KategoriAdi";
            cmbKategori.ValueMember = "KategoriID";
            cmbKategori.DataSource = _kategoriServices.TumKategorileriGetir();
            cmbKategori.SelectedIndex = -1;

            cmbYazar.DisplayMember = "YazarAdi";
            cmbYazar.ValueMember = "YazarID";
            cmbYazar.DataSource = _yazarServices.TumYazarlariGetir();
            cmbYazar.SelectedIndex = -1;

            cmboxaOduncKitapAdi.DisplayMember = "KitapAdi";
            cmboxaOduncKitapAdi.ValueMember = "KitapID";
            cmboxaOduncKitapAdi.DataSource = _kitapServices.TumKitaplarýGetir();
            cmboxaOduncKitapAdi.SelectedIndex = -1;

            cmboxaOduncUyeAdi.DisplayMember = "AdSoyad";
            cmboxaOduncUyeAdi.ValueMember = "UyeId";
            cmboxaOduncUyeAdi.DataSource = _uyeServices.TümUyeleriGetir();
            cmboxaOduncUyeAdi.SelectedIndex = -1;
        }

        // Kategori adýnýn boþ olup olmadýðýný denetler
        public Boolean KategoriAlanKontrol()
        {
            if (string.IsNullOrWhiteSpace(txtboxKategoriAdi.Text))
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        // Kategori ID kutusunun dolu olduðunu doðrular
        public Boolean KategoriIdKontrol()
        {
            if (string.IsNullOrEmpty(txtboxKategoriID.Text))
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        // Kategori sekmesindeki giriþ alanlarýný sýfýrlar
        public void KategoriAlanlarýTemizle()
        {
            txtboxKategoriID.Clear();
            txtboxKategoriAdi.Clear();
        }

        // Kategori listesini yenileyerek ekrandaki tabloya basar
        public void KategoriListeGuncelle()
        {
            dataGridViewKategori.DataSource = _kategoriServices.TumKategorileriGetir();
        }

        // Tablodan bir kategoriye týklandýðýnda verileri yukarýdaki kutulara taþýr
        private void dataGridViewKategori_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewKategori.Rows[e.RowIndex];
                txtboxKategoriID.Text = row.Cells["KategoriID"].Value.ToString();
                txtboxKategoriAdi.Text = row.Cells["KategoriAdi"].Value.ToString();
            }
        }

        // Yazar adý alanýnýn doðruluðunu kontrol eder
        public Boolean YazarAlanKontrol()
        {
            if (string.IsNullOrWhiteSpace(txtboxYazarAdi.Text))
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        // Yazar ID alanýnýn doluluðunu kontrol eder
        public Boolean YazarIdKontrol()
        {
            if (string.IsNullOrEmpty(txtboxYazarID.Text))
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        // Yazar giriþ alanlarýný temizler
        public void YazarAlanlarýTemizle()
        {
            txtboxYazarID.Clear();
            txtboxYazarAdi.Clear();
        }

        // Yazar listesini günceller
        public void YazarListeGuncelle()
        {
            dataGridViewYazar.DataSource = _yazarServices.TumYazarlariGetir();
        }

        // Seçilen yazarýn bilgilerini kutulara aktarýr
        private void dataGridViewYazar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewYazar.Rows[e.RowIndex];
                txtboxYazarID.Text = row.Cells["YazarID"].Value.ToString();
                txtboxYazarAdi.Text = row.Cells["YazarAdi"].Value.ToString();
            }
        }

        // Üye bilgilerinin eksiksiz girilip girilmediðini denetler
        public Boolean UyeAlanKontrol()
        {
            if (string.IsNullOrWhiteSpace(txtboxUyeAdSoyad.Text) ||
                string.IsNullOrWhiteSpace(txtboxUyeEmail.Text) ||
                string.IsNullOrWhiteSpace(txtboxUyeTelefon.Text))
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        // Üye ID'sinin varlýðýný denetler
        public Boolean UyeIdKontrol()
        {
            if (string.IsNullOrEmpty(txtboxUyeID.Text))
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        // Üye formunu boþaltýr
        public void UyeAlanlarýTemizle()
        {
            txtboxUyeID.Clear();
            txtboxUyeAdSoyad.Clear();
            txtboxUyeTelefon.Clear();
            txtboxUyeEmail.Clear();
        }

        // Üye tablosunu veritabanýndan tazeleyerek getirir
        public void UyeListeGuncelle()
        {
            dataGridViewUye.DataSource = _uyeServices.TümUyeleriGetir();
        }

        // Seçilen üyenin ID, Ad, Telefon ve Email bilgilerini ilgili kutulara yansýtýr
        private void dataGridViewUye_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                
                DataGridViewRow row = dataGridViewUye.Rows[e.RowIndex];

              
                txtboxUyeID.Text = row.Cells["UyeId"].Value.ToString();

               
                txtboxUyeAdSoyad.Text = row.Cells["AdSoyad"].Value.ToString();
                txtboxUyeTelefon.Text = row.Cells["Telefon"].Value.ToString();
                txtboxUyeEmail.Text = row.Cells["Email"].Value.ToString();
            }
        }

        // Kitap kayýt veya arama öncesi gerekli alanlarýn seçildiðinden emin olur
        public Boolean KitapAlanKontrol()
        {
            if (string.IsNullOrWhiteSpace(txtboxKitapAdi.Text) ||
               string.IsNullOrWhiteSpace(txtboxKitapISBN.Text) ||
               numericUpDownBasýmYili.Value == 0 ||
               numericUpDownStok.Value == 0 ||
               cmbKategori.SelectedIndex == -1 ||
               cmbYazar.SelectedIndex == -1)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        // Kitap ID alanýný kontrol eder
        public Boolean KitapIdKontrol()
        {
            if (string.IsNullOrWhiteSpace(txtboxKitapID.Text))
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        // Kitap formundaki giriþ alanlarýný varsayýlana döndürür
        public void KitapAlanlarýTemizle()
        {
            txtboxKitapID.Clear();
            txtboxKitapAdi.Clear();
            txtboxKitapISBN.Clear();
            numericUpDownBasýmYili.Value = 0;
            numericUpDownStok.Value = 0;
            cmbKategori.SelectedIndex = -1;
            cmbYazar.SelectedIndex = -1;
        }

        // Kitap listesini ViewModel kullanarak (iliþkili verilerle birlikte) günceller
        public void KitapListeGuncelle()
        {
            var kitapListesi = _kitapServices.JoinTumKitaplarýGetir();
            dataGridViewKitap.DataSource = kitapListesi;
        }

        // Tablodan kitap seçildiðinde ComboBox ve sayýsal alanlarý eþleþtirerek doldurur
        private void dataGridViewKitap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewKitap.Rows[e.RowIndex];

                txtboxKitapID.Text = row.Cells["KitapID"].Value.ToString();
                txtboxKitapAdi.Text = row.Cells["KitapAdi"].Value.ToString();
                txtboxKitapISBN.Text = row.Cells["ISBN"].Value.ToString();
                numericUpDownBasýmYili.Value = Convert.ToDecimal(row.Cells["BasimYili"].Value);
                numericUpDownStok.Value = Convert.ToDecimal(row.Cells["Stok"].Value);

                cmbKategori.SelectedValue = row.Cells["KategoriID"].Value;
                cmbYazar.SelectedValue = row.Cells["YazarID"].Value;
            }
        }

        // Ödünç kayýt ID denetimi yapar
        public Boolean OduncIdKontrol()
        {
            if (string.IsNullOrWhiteSpace(txtboxOduncID.Text))
            {
                return false;
            }
            return true;
        }

        // Ödünç verme iþlemi için kitap ve üye seçimlerini kontrol eder
        public Boolean OduncAlanKontrol()
        {
            if (string.IsNullOrWhiteSpace(txtboxOduncID.Text) ||
                (int)cmboxaOduncKitapAdi.SelectedValue < 0 ||
                (int)cmboxaOduncUyeAdi.SelectedValue < 0)
            {
                return false;
            }
            return true;
        }

        // Ödünç sekmesindeki tarih ve seçim alanlarýný sýfýrlar
        public void OduncAlanlarýTemizle()
        {
            txtboxOduncID.Clear();
            cmboxaOduncKitapAdi.SelectedIndex = -1;
            cmboxaOduncUyeAdi.SelectedIndex = -1;
            dtpOduncAlisTarihi = default;
            dtpOduncIadeTarihi = default;
        }

        // Tüm ödünç kayýtlarýný Join iþlemi ile birlikte listeler
        public void OduncListesiniGuncelle()
        {
            dataGridViewOdunc.DataSource = _oduncServices.JoinTumduncleriGetir();
        }

        // Ödünç tablosundan seçim yapýldýðýnda kitap, üye ve tarihleri forma taþýr
        private void dataGridViewOdunc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewOdunc.Rows[e.RowIndex];

                txtboxOduncID.Text = row.Cells["OduncID"].Value.ToString();

                // ID deðerini alýp ComboBox'a 'Seçili Deðer' olarak veriyoruz
                if (row.Cells["KitapID"].Value != null)
                    cmboxaOduncKitapAdi.SelectedValue = Convert.ToInt32(row.Cells["KitapID"].Value);

                if (row.Cells["UyeID"].Value != null)
                    cmboxaOduncUyeAdi.SelectedValue = Convert.ToInt32(row.Cells["UyeID"].Value);

                dtpOduncAlisTarihi.Value = Convert.ToDateTime(row.Cells["OduncTarihi"].Value);
            }
        }

        // Yeni kitap ekleme butonuna basýldýðýnda doðrulama yapar ve servisi çaðýrýr
        private void btnKitapEkle_Click(object sender, EventArgs e)
        {
            if (KitapIdKontrol())
            {
                MessageBox.Show("Hatalý iþlem! ID otomatik atanýr, lütfen ID alanýný boþ býrakýn.");
            }
            else if (!KitapAlanKontrol())
            {
                MessageBox.Show("Kitap bilgileri eksik!\n" +
                    "Lütfen Kitap Adý, ISBN, Stok, Kategori ve Yazar seçimlerini kontrol edin.");
            }
            else
            {
                Kitap kitap = new Kitap()
                {
                    KitapAdi = txtboxKitapAdi.Text,
                    ISBN = txtboxKitapISBN.Text,
                    BasimYili = (int)numericUpDownBasýmYili.Value,
                    Stok = (int)numericUpDownStok.Value,
                    KategoriID = (int)cmbKategori.SelectedValue,
                    YazarID = (int)cmbYazar.SelectedValue,
                };

                _kitapServices.KitapEkle(kitap);
                MessageBox.Show("Kitap Baþarý ile oluþturuldu");
                KitapListeGuncelle();
                KitapAlanlarýTemizle();
            }
        }

        // Girilen kriterlere göre kitap arama servisini çalýþtýrýr
        private void btnKitapAra_Click(object sender, EventArgs e)
        {
            Kitap kitap = new Kitap();
            kitap.KitapAdi = txtboxKitapAdi.Text;
            kitap.ISBN = txtboxKitapISBN.Text;
            kitap.BasimYili = (int)numericUpDownBasýmYili.Value;
            kitap.Stok = (int)numericUpDownStok.Value;

            if (cmbKategori.SelectedValue != null)
            {
                kitap.KategoriID = Convert.ToInt32(cmbKategori.SelectedValue);
            }

            if (cmbYazar.SelectedValue != null)
            {
                kitap.YazarID = Convert.ToInt32(cmbYazar.SelectedValue);
            }

            if (int.TryParse(txtboxKitapID.Text, out int gelenId))
            {
                kitap.KitapID = gelenId;
            }

            dataGridViewKitap.DataSource = _kitapServices.KÝtapAra(kitap);
            KitapAlanlarýTemizle();
        }

        // ID alanýna göre veritabanýndan kitap siler
        private void btnKitapSil_Click(object sender, EventArgs e)
        {
            if (KitapIdKontrol())
            {
                try
                {
                    _kitapServices.KitapSil(int.Parse(txtboxKitapID.Text));
                    MessageBox.Show($"{txtboxKitapID.Text} ID'li kitap baþarýyla silindi.");
                    KitapListeGuncelle();
                    KitapAlanlarýTemizle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Eksik alan!!\n" +
                     "Lütfen Silmek istediðiniz ID'yi giriniz");
            }
        }

        // Mevcut bir kitabýn bilgilerini formdaki yeni deðerlerle günceller
        private void btnKitapGuncelle_Click(object sender, EventArgs e)
        {
            if (KitapIdKontrol() && KitapAlanKontrol())
            {
                try
                {
                    Kitap guncellenecekKitap = new Kitap()
                    {
                        KitapID = int.Parse(txtboxKitapID.Text),
                        KitapAdi = txtboxKitapAdi.Text,
                        ISBN = txtboxKitapISBN.Text,
                        BasimYili = (int)numericUpDownBasýmYili.Value,
                        Stok = (int)numericUpDownStok.Value,
                        KategoriID = (int)cmbKategori.SelectedValue,
                        YazarID = (int)cmbYazar.SelectedValue
                    };

                    _kitapServices.KitapGuncelle(guncellenecekKitap);
                    MessageBox.Show($"{guncellenecekKitap.KitapID} ID'li kitap baþarýyla güncellendi.");
                    KitapListeGuncelle();
                    KitapAlanlarýTemizle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Eksik alan!!\n" +
                    "Lütfen geçerli tüm alanlarý doldurunuz.");
            }
        }

        // Kategori arama fonksiyonu
        private void btnKategoriAra_Click(object sender, EventArgs e)
        {
            Kategori kategori = new Kategori()
            {
                KategoriAdi = txtboxKategoriAdi.Text
            };

            dataGridViewKategori.DataSource = _kategoriServices.KategoriAra(kategori);
            KategoriAlanlarýTemizle();
            KategoriListeGuncelle();
        }

        // Yeni bir kategori ekler
        private void btnKategoriEkle_Click(object sender, EventArgs e)
        {
            if (KategoriIdKontrol() && !KategoriAlanKontrol())
            {
                MessageBox.Show("Hatalý ve eksik bilgi\n" +
                    "ID otomatik atanýr!!");
            }
            else if (KategoriIdKontrol())
            {
                MessageBox.Show("ID otomatik atanýr!!");
            }
            else if (!KategoriAlanKontrol())
            {
                MessageBox.Show("Kategori adý alaný boþ.\n" +
                    "Lütfen Kategori adý giriniz");
            }
            else
            {
                Kategori kategori = new Kategori()
                {
                    KategoriAdi = txtboxKategoriAdi.Text
                };

                _kategoriServices.KategoriEkle(kategori);
                MessageBox.Show(" Kategori baþarý ile Eklendi");
                KategoriAlanlarýTemizle();
                KategoriListeGuncelle();
            }
        }

        // ID'si girilen kategoriyi siler
        private void btnKategoriSil_Click(object sender, EventArgs e)
        {
            if (KategoriIdKontrol())
            {
                try
                {
                    _kategoriServices.KategoriSil(int.Parse(txtboxKategoriID.Text));
                    MessageBox.Show(txtboxKategoriID.Text + " ID'li kategori silindi ");
                    KategoriListeGuncelle();
                    KategoriAlanlarýTemizle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            else
            {
                MessageBox.Show("Eksik alan!!\n" +
                    "Lütfen Silmek istediðiniz ID'yi giriniz");
            }
        }

        // Kategori adýný günceller
        private void btnKategoriGuncelle_Click(object sender, EventArgs e)
        {
            if (KategoriIdKontrol() && KategoriAlanKontrol())
            {
                Kategori kategori = new Kategori
                {
                    KategoriAdi = txtboxKategoriAdi.Text,
                    KategoriID = int.Parse(txtboxKategoriID.Text)
                };
                try
                {
                    _kategoriServices.KategoriGuncelle(kategori);
                    MessageBox.Show($"{kategori.KategoriID}'li kategori güncellendi");
                    KategoriListeGuncelle();
                    KategoriAlanlarýTemizle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Eksik alan!!\n" +
                    "Lütfen geçerli tüm alanlarý doldurunuz.");
            }
        }

        // Yeni bir yazar ekler
        private void btnYazarEkle_Click(object sender, EventArgs e)
        {
            if (YazarIdKontrol() && !YazarAlanKontrol())
            {
                MessageBox.Show("Hatalý ve eksik bilgi\n" +
                    "ID otomatik atanýr!!");
            }
            else if (YazarIdKontrol())
            {
                MessageBox.Show("ID otomatik atanýr!!");
            }
            else if (!YazarAlanKontrol())
            {
                MessageBox.Show("Kategori Adý alaný boþ.\n" +
                    "Lütfen Kategori adý giriniz");
            }
            else
            {
                Yazar yazar = new Yazar
                {
                    YazarAdi = txtboxYazarAdi.Text
                };

                _yazarServices.YazarEkle(yazar);
                MessageBox.Show(" Yazar baþarý ile Eklendi");
                YazarListeGuncelle();
                YazarAlanlarýTemizle();
            }
        }

        // Yazarý ID'sine göre siler
        private void btnYazarSil_Click(object sender, EventArgs e)
        {
            if (YazarIdKontrol())
            {
                try
                {
                    _yazarServices.YazarSil(int.Parse(txtboxYazarID.Text));
                    MessageBox.Show(txtboxYazarID.Text + " ID'li yazar silindi ");
                    YazarListeGuncelle();
                    YazarAlanlarýTemizle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            else
            {
                MessageBox.Show("Eksik alan!!\n" +
                    "Lütfen Silmek istediðiniz ID'yi giriniz");
            }
        }

        // Yazar adýný günceller
        private void btnYazarGüncelle_Click(object sender, EventArgs e)
        {
            if (YazarIdKontrol() && YazarAlanKontrol())
            {
                Yazar yazar = new Yazar()
                {
                    YazarAdi = txtboxYazarAdi.Text,
                    YazarID = int.Parse(txtboxYazarID.Text)
                };

                try
                {
                    _yazarServices.YazarGuncelle(yazar);
                    MessageBox.Show($"{yazar.YazarID}'li kategori güncellendi");
                    KategoriAlanlarýTemizle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Eksik alan!!\n" +
                    "Lütfen geçerli tüm alanlarý doldurunuz.");
            }
        }

        // Yazarlarý isimlerine göre arar
        private void btnYazarAra_Click(object sender, EventArgs e)
        {
            Yazar yazar = new Yazar()
            {
                YazarAdi = txtboxYazarAdi.Text
            };

            dataGridViewYazar.DataSource = _yazarServices.YazarAra(yazar);
            YazarAlanlarýTemizle();
        }

        // Yeni bir üye kaydý açar
        private void btnUyeEkle_Click(object sender, EventArgs e)
        {
            if (UyeIdKontrol() && !UyeAlanKontrol())
            {
                MessageBox.Show("Hatalý ve eksik bilgi\n" +
                    "ID otomatik atanýr!!");
            }
            else if (UyeIdKontrol())
            {
                MessageBox.Show("ID otomatik atanýr!!");
            }
            else if (!UyeAlanKontrol())
            {
                MessageBox.Show("Uye Adý alaný boþ.\n" +
                    "Lütfen Uye adý giriniz");
            }
            else
            {
                Uye uye = new Uye()
                {
                    AdSoyad = txtboxUyeAdSoyad.Text,
                    Telefon = txtboxUyeTelefon.Text,
                    Email = txtboxUyeEmail.Text
                };
                _uyeServices.UyeEkle(uye);
                MessageBox.Show(" Uye baþarý ile eklendi");
                UyeListeGuncelle();
                UyeAlanlarýTemizle();
            }
        }

        // Üyeleri girilen bilgilere göre filtreler
        private void btnUyeAra_Click(object sender, EventArgs e)
        {
            Uye uye = new Uye()
            {
                AdSoyad = txtboxUyeAdSoyad.Text,
                Telefon = txtboxUyeTelefon.Text,
                Email = txtboxUyeEmail.Text
            };

            if (int.TryParse(txtboxUyeID.Text, out int gelenId))
            {
                uye.UyeId = gelenId;
            }

            dataGridViewUye.DataSource = _uyeServices.UyeAra(uye);
            UyeAlanlarýTemizle();
        }

        // Üye kaydýný siler
        private void btnUyeSil_Click(object sender, EventArgs e)
        {
            if (UyeIdKontrol())
            {
                try
                {
                    _uyeServices.UyeSil(int.Parse(txtboxUyeID.Text));
                    MessageBox.Show(txtboxUyeID.Text + " ID'li yazar silindi ");
                    UyeListeGuncelle();
                    UyeAlanlarýTemizle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            else
            {
                MessageBox.Show("Eksik alan!!\n" +
                    "Lütfen Silmek istediðiniz ID'yi giriniz");
            }
        }

        // Üye iletiþim ve ad bilgilerini günceller
        private void btnUyeGuncelle_Click(object sender, EventArgs e)
        {
            if (UyeIdKontrol() && UyeAlanKontrol())
            {
                Uye uye = new Uye()
                {
                    UyeId = int.Parse(txtboxUyeID.Text),
                    AdSoyad = txtboxUyeAdSoyad.Text,
                    Telefon = txtboxUyeTelefon.Text,
                    Email = txtboxUyeEmail.Text
                };

                try
                {
                    _uyeServices.UyeGuncelle(uye);
                    MessageBox.Show($"{uye.UyeId}'li Uye güncellendi");
                    UyeListeGuncelle();
                    UyeAlanlarýTemizle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Eksik alan!!\n" +
                    "Lütfen geçerli tüm alanlarý doldurunuz.");
            }
        }

        // Ödünç alma iþlemlerini kriterlere göre arar
        private void btnOduncAra_Click(object sender, EventArgs e)
        {
            try
            {
                int.TryParse(txtboxOduncID.Text, out int oduncId);
                int kitapId = Convert.ToInt32(cmboxaOduncKitapAdi.SelectedValue);
                int uyeId = Convert.ToInt32(cmboxaOduncUyeAdi.SelectedValue);

                if (oduncId == 0 && kitapId == 0 && uyeId == 0 && !dtpOduncAlisTarihi.Checked)
                {
                    dataGridViewOdunc.DataSource = _oduncServices.JoinTumduncleriGetir();
                    return;
                }

                Odunc aramaKriteri = new Odunc()
                {
                    OduncID = oduncId,
                    KitapID = kitapId,
                    UyeID = uyeId,
                    OduncTarihi = dtpOduncAlisTarihi.Checked ? dtpOduncAlisTarihi.Value : default
                };

                var sonuclar = _oduncServices.Ara(aramaKriteri);

                if (sonuclar != null && sonuclar.Count > 0)
                {
                    dataGridViewOdunc.DataSource = sonuclar;
                }
                else
                {
                    OduncListesiniGuncelle();
                }
            }
            catch (Exception ex) { MessageBox.Show("Arama hatasý: " + ex.Message); }
        }

        // Yeni bir ödünç alma kaydý açar ve stok durumunu günceller
        private void btnOduncAL_Click(object sender, EventArgs e)
        {
            if (cmboxaOduncKitapAdi.SelectedValue == null || cmboxaOduncUyeAdi.SelectedValue == null)
            {
                MessageBox.Show("Lütfen Kitap ve Üye seçimini yapýnýz.");
                return;
            }

            try
            {
                Odunc odunc = new Odunc()
                {
                    KitapID = Convert.ToInt32(cmboxaOduncKitapAdi.SelectedValue),
                    UyeID = Convert.ToInt32(cmboxaOduncUyeAdi.SelectedValue),
                    OduncTarihi = dtpOduncAlisTarihi.Value,
                    IadeTarihi = dtpOduncIadeTarihi.Checked ? dtpOduncIadeTarihi.Value : (DateTime?)null
                };

                if (!OduncIdKontrol())
                {
                    _oduncServices.OduncVer(odunc);
                    MessageBox.Show("Kitap baþarýyla ödünç verildi.");
                    OduncListesiniGuncelle();
                    OduncAlanlarýTemizle();
                }
                else
                {
                    MessageBox.Show("ID otomatik atanýr lütfen ID kutusunu boþ býrakýnýz.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluþtu: " + ex.Message);
            }
        }

        // Ödünç alýnan bir kitabýn iadesini gerçekleþtirir
        private void btnOduncKitapÝadeEt_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtboxOduncID.Text))
            {
                try
                {
                    Odunc odunc = new Odunc()
                    {
                        OduncID = int.Parse(txtboxOduncID.Text),
                        IadeTarihi = DateTime.Now
                    };

                    _oduncServices.IadeEt(odunc);
                    MessageBox.Show("Kitap iade alýnmýþtýr. Stok güncellendi.");
                    OduncListesiniGuncelle();
                    OduncAlanlarýTemizle();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
            else { MessageBox.Show("Lütfen listeden iade edilecek kaydý seçiniz."); }
        }

        // Ödünç kaydýný ID'ye göre siler
        private void btnOduncSil_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtboxOduncID.Text))
            {
                try
                {
                    int id = int.Parse(txtboxOduncID.Text);
                    _oduncServices.Sil(id);
                    MessageBox.Show($"{id} ID'li kayýt silinmiþtir.");
                    OduncListesiniGuncelle();
                    OduncAlanlarýTemizle();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
            else { MessageBox.Show("Lütfen silinecek kaydýn ID'sini giriniz."); }
        }

        // Mevcut ödünç alma kaydýnýn tarihlerini veya kiþilerini günceller
        private void btnOduncGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtboxOduncID.Text)) { MessageBox.Show("Güncellenecek kaydý seçiniz."); return; }

            try
            {
                Odunc odunc = new Odunc()
                {
                    OduncID = int.Parse(txtboxOduncID.Text),
                    KitapID = Convert.ToInt32(cmboxaOduncKitapAdi.SelectedValue),
                    UyeID = Convert.ToInt32(cmboxaOduncUyeAdi.SelectedValue),
                    OduncTarihi = dtpOduncAlisTarihi.Value,
                    IadeTarihi = dtpOduncIadeTarihi.Checked ? dtpOduncIadeTarihi.Value : (DateTime?)null
                };

                _oduncServices.Guncelle(odunc);
                MessageBox.Show("Kayýt güncellendi.");
                OduncListesiniGuncelle();
                OduncAlanlarýTemizle();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }


    }
}