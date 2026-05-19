using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using YurtOtomasyonu.BusinessLayer.Abstract;
using YurtOtomasyonu.EntityLayer.Enum;
using YurtOtomasyonu.WPF.Models;
using YurtOtomasyonu.WPF.ViewModels.AdminViewModels;
using YurtOtomasyonu.WPF.Views.AdminViews;
using YurtOtomasyonu.WPF.Views.AuthViews;
using YurtOtomasyonu.WPF.Views.OgrenciViews;

namespace YurtOtomasyonu.WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Servisler - App.xaml.cs'de DI container'dan inject edilir
        private readonly IAuthService _authService;
        private readonly IKullaniciService _kullaniciService;
        private readonly IOdaService _odaService;
        private readonly IKayitService _kayitService;
        private readonly IYoklamaService _yoklamaService;
        private readonly AutoMapper.IMapper _mapper;

        public MainWindow(
            IAuthService authService,
            IKullaniciService kullaniciService,
            IOdaService odaService,
            IKayitService kayitService,
            IYoklamaService yoklamaService,
            AutoMapper.IMapper mapper)
        {
            InitializeComponent();
            _authService = authService;
            _kullaniciService = kullaniciService;
            _odaService = odaService;
            _kayitService = kayitService;
            _yoklamaService = yoklamaService;
            _mapper = mapper;

            GosterLogin();
        }

        // ── Login ──────────────────────────────────────────────
        private void GosterLogin()
        {
            var loginVm = new LoginViewModel(_authService);
            loginVm.LoginBasarili += OnLoginBasarili;

            var loginView = new LoginView();
            loginView.DataContext = loginVm;

            MainContent.Content = loginView;
        }

        private void OnLoginBasarili(SessionModel session)
        {
            SessionModel.Current = session; 
            if (session.Rol == Rol.Admin)
                GosterAdminPanel(session);
            else
                GosterOgrenciPanel(session);
        }

        // ── Admin Panel ────────────────────────────────────────
        private void GosterAdminPanel(SessionModel session)
        {
            var adminPanelVm = new AdminPanelViewModel { KullaniciAdi = session.TamAd };

            var ogrenciVm = new OgrenciYonetimViewModel(_kullaniciService, _kayitService, _mapper);
            var odaVm = new OdaYonetimViewModel(_odaService, _kayitService, _mapper);
            var kayitVm = new KayitYonetimViewModel(_kayitService, _kullaniciService, _odaService, _mapper);
            var yoklamaVm = new YoklamaViewModel(_yoklamaService, _kullaniciService, _mapper);

            // View'ları oluştur, ViewModel'leri DataContext olarak set et
            var ogrenciView = new OgrenciYonetimView(_kullaniciService);
            ogrenciView.DataContext = ogrenciVm;

            var odaView = new OdaYonetimView();
            odaView.DataContext = odaVm;

            var kayitView = new KayitYonetimView();
            kayitView.DataContext = kayitVm;

            var yoklamaView = new YoklamaView();
            yoklamaView.DataContext = yoklamaVm;

            var adminPanel = new AdminPanelView(ogrenciView, odaView, kayitView, yoklamaView, adminPanelVm);
            adminPanel.CikisIstendi += () => { SessionModel.Current = null; GosterLogin(); };

            MainContent.Content = adminPanel;
        }

        // ── Öğrenci Panel ──────────────────────────────────────
        private void GosterOgrenciPanel(SessionModel session)
        {
            var anasayfaVm = new Views.OgrenciViews.OgrenciAnasayfaViewModel(_kayitService, _yoklamaService, _mapper);
            var odaVm = new Views.OgrenciViews.OgrenciOdaViewModel(_kayitService, _odaService, _mapper);
            var yoklamaVm = new Views.OgrenciViews.OgrenciYoklamaViewModel(_yoklamaService, _mapper);

            var anasayfa = new OgrenciAnasayfaView(anasayfaVm);
            var odaView = new OgrenciOdaView(odaVm);
            var yoklamaView = new OgrenciYoklamaView(yoklamaVm);

            var panel = new OgrenciPanelView(anasayfa, odaView, yoklamaView);
            panel.CikisIstendi += () =>
            {
                SessionModel.Current = null;
                GosterLogin();
            };

            MainContent.Content = panel;
        }
    }
}