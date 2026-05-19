using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.BusinessLayer.Abstract;
using YurtOtomasyonu.WPF.Commands;
using YurtOtomasyonu.WPF.Models;
using YurtOtomasyonu.WPF.ViewModels.Base;

namespace YurtOtomasyonu.WPF.ViewModels.AdminViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly IAuthService _authService;

        private string _kullaniciAdi = string.Empty;
        private string _hataMessaji = string.Empty;
        private bool _yukleniyor;

        public string KullaniciAdi
        {
            get => _kullaniciAdi;
            set => SetProperty(ref _kullaniciAdi, value);
        }

        public string HataMesaji
        {
            get => _hataMessaji;
            set => SetProperty(ref _hataMessaji, value);
        }

        public bool Yukleniyor
        {
            get => _yukleniyor;
            set => SetProperty(ref _yukleniyor, value);
        }

        public RelayCommand LoginCommand { get; }

        // Parola PasswordBox'tan code-behind ile set edilir (güvenlik)
        public string? Parola { private get; set; }

        // Login başarılı olunca tetiklenir
        public event Action<SessionModel>? LoginBasarili;

        public LoginViewModel(IAuthService authService)
        {
            _authService = authService;
            LoginCommand = new RelayCommand(Login, CanLogin);
        }

        private bool CanLogin() => !string.IsNullOrWhiteSpace(KullaniciAdi);

        private void Login()
        {
            HataMesaji = string.Empty;

            if (string.IsNullOrWhiteSpace(Parola))
            {
                HataMesaji = "Parola bos birakilamaz.";
                return;
            }

            Yukleniyor = true;
            try
            {
                var kullanici = _authService.Login(KullaniciAdi, Parola);
                if (kullanici == null)
                {
                    HataMesaji = "Kullanici adi veya parola yanlis.";
                    return;
                }

                var session = new SessionModel
                {
                    KullaniciId = kullanici.Id,
                    TamAd = $"{kullanici.Ad} {kullanici.Soyad}",
                    KullaniciAdi = kullanici.KullaniciAdi,
                    Rol = kullanici.Rol
                };

                LoginBasarili?.Invoke(session);
            }
            catch (Exception ex)
            {
                HataMesaji = $"Hata: {ex.Message}";
            }
            finally
            {
                Yukleniyor = false;
            }
        }
    }
}
