using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.EntityLayer.Enum;
using YurtOtomasyonu.WPF.Models;
using YurtOtomasyonu.WPF.ViewModels.Base;

namespace YurtOtomasyonu.WPF.ViewModels
{
    public class AppViewModel : BaseViewModel
    {
        private BaseViewModel? _currentView;
        private bool _isLoggedIn;
        private string _kullaniciAdi = string.Empty;
        private string _rolAdi = string.Empty;

        public BaseViewModel? CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        public bool IsLoggedIn
        {
            get => _isLoggedIn;
            set => SetProperty(ref _isLoggedIn, value);
        }

        public string KullaniciAdi
        {
            get => _kullaniciAdi;
            set => SetProperty(ref _kullaniciAdi, value);
        }

        public string RolAdi
        {
            get => _rolAdi;
            set => SetProperty(ref _rolAdi, value);
        }

        public void OnLoginSuccess(SessionModel session)
        {
            SessionModel.Current = session;
            IsLoggedIn = true;
            KullaniciAdi = session.TamAd;
            RolAdi = session.Rol == Rol.Admin ? "Admin" : "Ogrenci";
        }

        public void OnLogout()
        {
            SessionModel.Current = null;
            IsLoggedIn = false;
            KullaniciAdi = string.Empty;
            RolAdi = string.Empty;
        }
    }
}
