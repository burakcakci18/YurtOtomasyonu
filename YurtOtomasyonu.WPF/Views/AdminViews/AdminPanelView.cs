using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using YurtOtomasyonu.WPF.ViewModels.AdminViewModels;

namespace YurtOtomasyonu.WPF.Views.AdminViews
{
    public partial class AdminPanelView : UserControl
    {
        private readonly OgrenciYonetimView _ogrenciView;
        private readonly OdaYonetimView _odaView;
        private readonly KayitYonetimView _kayitView;
        private readonly YoklamaView _yoklamaView;
        private readonly AdminPanelViewModel _adminVm;

        public event Action? CikisIstendi;

        public AdminPanelView(
            OgrenciYonetimView ogrenciView,
            OdaYonetimView odaView,
            KayitYonetimView kayitView,
            YoklamaView yoklamaView,
            AdminPanelViewModel adminVm)
        {
            InitializeComponent();
            _ogrenciView = ogrenciView;
            _odaView = odaView;
            _kayitView = kayitView;
            _yoklamaView = yoklamaView;
            _adminVm = adminVm;
            DataContext = adminVm;

            GosterOgrenciler();
        }

        private void GosterOgrenciler()
        {
            IcerikAlani.Content = _ogrenciView;  // ContentControl'e direkt view ver
            SetActiveButton(BtnOgrenciler);
        }

        private void BtnOgrenciler_Click(object sender, RoutedEventArgs e)
        {
            IcerikAlani.Content = _ogrenciView;
            if (_ogrenciView.DataContext is OgrenciYonetimViewModel vm) vm.Yukle();
            SetActiveButton(BtnOgrenciler);
        }

        private void BtnOdalar_Click(object sender, RoutedEventArgs e)
        {
            IcerikAlani.Content = _odaView;
            if (_odaView.DataContext is OdaYonetimViewModel vm) vm.Yukle();
            SetActiveButton(BtnOdalar);
        }

        private void BtnKayitlar_Click(object sender, RoutedEventArgs e)
        {
            IcerikAlani.Content = _kayitView;
            if (_kayitView.DataContext is KayitYonetimViewModel vm) vm.Yukle();
            SetActiveButton(BtnKayitlar);
        }

        private void BtnYoklama_Click(object sender, RoutedEventArgs e)
        {
            IcerikAlani.Content = _yoklamaView;
            if (_yoklamaView.DataContext is YoklamaViewModel vm) vm.Yukle();
            SetActiveButton(BtnYoklama);
        }

        private void BtnCikis_Click(object sender, RoutedEventArgs e)
        {
            CikisIstendi?.Invoke();
        }

        private void SetActiveButton(Button active)
        {
            var buttons = new[] { BtnOgrenciler, BtnOdalar, BtnKayitlar, BtnYoklama };
            foreach (var btn in buttons)
                btn.Style = btn == active
                    ? (Style)FindResource("NavButtonActive")
                    : (Style)FindResource("NavButton");
        }
    }

    // Admin panelin CurrentView'ini tutmak için
    public class AdminPanelViewModel : ViewModels.Base.BaseViewModel
    {
        private ViewModels.Base.BaseViewModel? _currentView;
        public string KullaniciAdi { get; set; } = string.Empty;

        public ViewModels.Base.BaseViewModel? CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }
    }
}
