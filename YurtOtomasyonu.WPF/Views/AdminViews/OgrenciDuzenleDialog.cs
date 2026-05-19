using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using YurtOtomasyonu.BusinessLayer.Abstract;
using YurtOtomasyonu.WPF.Models;

namespace YurtOtomasyonu.WPF.Views.AdminViews
{
    public partial class OgrenciDuzenleDialog : Window
    {
        private readonly IKullaniciService _kullaniciService;
        private readonly KullaniciModel _model;

        public OgrenciDuzenleDialog(IKullaniciService kullaniciService, KullaniciModel model)
        {
            InitializeComponent();
            _kullaniciService = kullaniciService;
            _model = model;

            // Mevcut değerleri forma doldur
            var parcalar = model.TamAd.Split(' ');
            AdBox.Text = parcalar[0];
            SoyadBox.Text = parcalar.Length > 1
                ? string.Join(" ", parcalar.Skip(1))
                : string.Empty;
            AktifCheck.IsChecked = model.AktifMi;
            KullaniciAdiText.Text = $"@{model.KullaniciAdi}";
        }

        private void BtnKapat_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void BtnKaydet_Click(object sender, RoutedEventArgs e)
        {
            HataText.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(AdBox.Text) ||
                string.IsNullOrWhiteSpace(SoyadBox.Text))
            {
                HataText.Text = "Ad ve soyad boş bırakılamaz.";
                HataText.Visibility = Visibility.Visible;
                return;
            }

            try
            {
                // Mevcut entity'yi güncelle
                var kullanici = _kullaniciService.GetById(_model.Id);
                if (kullanici == null)
                {
                    HataText.Text = "Öğrenci bulunamadı.";
                    HataText.Visibility = Visibility.Visible;
                    return;
                }

                kullanici.Ad = AdBox.Text.Trim();
                kullanici.Soyad = SoyadBox.Text.Trim();
                kullanici.AktifMi = AktifCheck.IsChecked == true;

                _kullaniciService.OgrenciGuncelle(kullanici);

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
