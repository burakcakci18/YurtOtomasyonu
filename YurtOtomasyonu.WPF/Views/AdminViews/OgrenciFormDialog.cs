using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using YurtOtomasyonu.BusinessLayer.Abstract;
using YurtOtomasyonu.EntityLayer;
using YurtOtomasyonu.EntityLayer.Enum;

namespace YurtOtomasyonu.WPF.Views.AdminViews
{
    public partial class OgrenciFormDialog : Window
    {
        private readonly IKullaniciService _kullaniciService;

        // DI yerine ServiceLocator kullanmak istemeyenler için
        // constructor injection ile dışarıdan verilmeli
        public OgrenciFormDialog(IKullaniciService kullaniciService)
        {
            InitializeComponent();
            _kullaniciService = kullaniciService;
        }

        // Tasarım zamanı için parametresiz (XAML preview)
        public OgrenciFormDialog() { InitializeComponent(); }

        private void BtnKapat_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void BtnKaydet_Click(object sender, RoutedEventArgs e)
        {
            HataText.Visibility = Visibility.Collapsed;

            // Validasyon
            if (string.IsNullOrWhiteSpace(AdBox.Text) ||
                string.IsNullOrWhiteSpace(SoyadBox.Text) ||
                string.IsNullOrWhiteSpace(KullaniciAdiBox.Text) ||
                string.IsNullOrWhiteSpace(ParolaBox.Password))
            {
                HataText.Text = "Tüm alanlar zorunludur.";
                HataText.Visibility = Visibility.Visible;
                return;
            }

            if (ParolaBox.Password.Length < 6)
            {
                HataText.Text = "Parola en az 6 karakter olmalıdır.";
                HataText.Visibility = Visibility.Visible;
                return;
            }

            try
            {
                var kullanici = new Kullanici
                {
                    Ad = AdBox.Text.Trim(),
                    Soyad = SoyadBox.Text.Trim(),
                    KullaniciAdi = KullaniciAdiBox.Text.Trim(),
                    Parola = ParolaBox.Password,
                    Rol = Rol.Ogrenci
                };

                _kullaniciService.OgrenciEkle(kullanici);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                HataText.Text = ex.Message;
                HataText.Visibility = Visibility.Visible;
            }
        }
    }
}
