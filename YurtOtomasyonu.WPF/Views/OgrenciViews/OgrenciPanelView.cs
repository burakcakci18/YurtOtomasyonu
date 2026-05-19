using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using YurtOtomasyonu.WPF.Models;

namespace YurtOtomasyonu.WPF.Views.OgrenciViews
{
    public partial class OgrenciPanelView : UserControl
    {
        private readonly OgrenciAnasayfaView _anasayfaView;
        private readonly OgrenciOdaView _odaView;
        private readonly OgrenciYoklamaView _yoklamaView;

        public event Action? CikisIstendi;

        public OgrenciPanelView(
            OgrenciAnasayfaView anasayfaView,
            OgrenciOdaView odaView,
            OgrenciYoklamaView yoklamaView)
        {
            InitializeComponent();

            _anasayfaView = anasayfaView;
            _odaView = odaView;
            _yoklamaView = yoklamaView;

            // Kullanıcı adını sidebar'a bağla
            var session = SessionModel.Current;
            if (session != null)
                DataContext = new { KullaniciAdi = session.TamAd };

            GosterAnasayfa();
        }

        private void GosterAnasayfa()
        {
            IcerikAlani.Content = _anasayfaView;
            SetActive(BtnAnasayfa);
        }

        private void BtnAnasayfa_Click(object sender, RoutedEventArgs e)
        {
            GosterAnasayfa();
        }

        private void BtnOdaim_Click(object sender, RoutedEventArgs e)
        {
            IcerikAlani.Content = _odaView;
            if (_odaView.DataContext is OgrenciOdaViewModel vm) vm.Yukle();
            SetActive(BtnOdaim);
        }

        private void BtnYoklamalarim_Click(object sender, RoutedEventArgs e)
        {
            IcerikAlani.Content = _yoklamaView;
            if (_yoklamaView.DataContext is OgrenciYoklamaViewModel vm) vm.Yukle();
            SetActive(BtnYoklamalarim);
        }

        private void BtnCikis_Click(object sender, RoutedEventArgs e)
        {
            CikisIstendi?.Invoke();
        }

        private void SetActive(Button active)
        {
            var buttons = new[] { BtnAnasayfa, BtnOdaim, BtnYoklamalarim };
            foreach (var btn in buttons)
            {
                btn.Style = btn == active
                    ? (Style)FindResource("NavButtonActive")
                    : (Style)FindResource("NavButton");
            }
        }
    }
}
