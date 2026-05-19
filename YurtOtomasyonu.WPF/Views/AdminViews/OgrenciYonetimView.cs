using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using YurtOtomasyonu.BusinessLayer.Abstract;
using YurtOtomasyonu.WPF.Models;
using YurtOtomasyonu.WPF.ViewModels.AdminViewModels;

namespace YurtOtomasyonu.WPF.Views.AdminViews
{
    public partial class OgrenciYonetimView : UserControl
    {
        private readonly IKullaniciService _kullaniciService;

        public OgrenciYonetimView(IKullaniciService kullaniciService)
        {
            InitializeComponent();
            _kullaniciService = kullaniciService;
        }

        private void BtnYeniOgrenci_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OgrenciFormDialog(_kullaniciService); 
            dialog.Owner = Window.GetWindow(this);
            if (dialog.ShowDialog() == true && DataContext is OgrenciYonetimViewModel vm)
                vm.Yukle();
        }

        private void BtnDuzenle_Click(object sender, RoutedEventArgs e)
        {
            // Tıklanan satırın DataContext'i o öğrencinin modeli
            var btn = sender as Button;
            var model = btn?.DataContext as KullaniciModel;
            if (model == null) return;

            var dialog = new OgrenciDuzenleDialog(_kullaniciService, model);
            dialog.Owner = Window.GetWindow(this);
            if (dialog.ShowDialog() == true && DataContext is OgrenciYonetimViewModel vm)
                vm.Yukle();
        }
    }
}
