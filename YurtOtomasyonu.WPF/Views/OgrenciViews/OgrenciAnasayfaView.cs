using AutoMapper;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using YurtOtomasyonu.BusinessLayer.Abstract;
using YurtOtomasyonu.EntityLayer.Enum;
using YurtOtomasyonu.WPF.Commands;
using YurtOtomasyonu.WPF.Models;
using YurtOtomasyonu.WPF.ViewModels.Base;

namespace YurtOtomasyonu.WPF.Views.OgrenciViews
{
    public partial class OgrenciAnasayfaView : UserControl
    {
        private readonly OgrenciAnasayfaViewModel _vm;

        public OgrenciAnasayfaView(OgrenciAnasayfaViewModel vm)
        {
            InitializeComponent();
            _vm = vm;
            DataContext = vm;

            // IsLoaded kontrolü yerine Loaded event'i kullan
            Loaded += (s, e) => _vm.Yukle();
        }

        // Başka sayfadan geri dönünce de yenile
        protected override void OnVisualParentChanged(System.Windows.DependencyObject oldParent)
        {
            base.OnVisualParentChanged(oldParent);
            if (IsLoaded) _vm.Yukle();
        }
    }

    public class OgrenciAnasayfaViewModel : BaseViewModel
    {
        private readonly IKayitService _kayitService;
        private readonly IYoklamaService _yoklamaService;
        private readonly IMapper _mapper;

        private string _tamAd = string.Empty;
        private string _odaNo = "—";
        private string _kayitDurumu = "Kayıt yok";
        private bool _bugunYoklamaVerildi;
        private int _sonOtuzGunVar;
        private ObservableCollection<YoklamaModel> _sonYoklamalar = new();

        public string TamAd { get => _tamAd; set => SetProperty(ref _tamAd, value); }
        public string OdaNo { get => _odaNo; set => SetProperty(ref _odaNo, value); }
        public string KayitDurumu { get => _kayitDurumu; set => SetProperty(ref _kayitDurumu, value); }
        public bool BugunYoklamaVerildi { get => _bugunYoklamaVerildi; set => SetProperty(ref _bugunYoklamaVerildi, value); }
        public int SonOtuzGunVar { get => _sonOtuzGunVar; set => SetProperty(ref _sonOtuzGunVar, value); }
        public DateTime Bugun => DateTime.Today;

        public ObservableCollection<YoklamaModel> SonYoklamalar
        {
            get => _sonYoklamalar;
            set => SetProperty(ref _sonYoklamalar, value);
        }

        public RelayCommand YoklamaVerCommand { get; }

        private int KullaniciId => SessionModel.Current!.KullaniciId;

        public OgrenciAnasayfaViewModel(IKayitService kayitService,
            IYoklamaService yoklamaService, IMapper mapper)
        {
            _kayitService = kayitService;
            _yoklamaService = yoklamaService;
            _mapper = mapper;

            TamAd = SessionModel.Current?.TamAd ?? string.Empty;
            YoklamaVerCommand = new RelayCommand(YoklamaVer, () => !BugunYoklamaVerildi);
        }

        public void Yukle()
        {
            try
            {
                // Oda bilgisi
                var kayit = _kayitService.GetOgrenciKaydi(KullaniciId);
                OdaNo = kayit?.Oda?.OdaNo ?? "—";
                KayitDurumu = kayit != null ? "Aktif Kayıt" : "Kayıt yok";

                // Bugün yoklama verildi mi
                BugunYoklamaVerildi = _yoklamaService.BugunYoklamaVerildiMi(KullaniciId);

                // Son 30 gün istatistik
                var tumYoklamalar = _yoklamaService.GetOgrenciYoklamalar(KullaniciId).ToList();
                var otuzGunOnce = DateTime.Today.AddDays(-30);
                SonOtuzGunVar = tumYoklamalar.Count(y =>
                    y.Tarih >= otuzGunOnce && y.Durum == YoklamaDurumu.Var);

                // Son 10 yoklama
                SonYoklamalar = new ObservableCollection<YoklamaModel>(
                    _mapper.Map<IEnumerable<YoklamaModel>>(tumYoklamalar.Take(10)));
            }
            catch { }
        }

        private void YoklamaVer()
        {
            try
            {
                _yoklamaService.YoklamaAl(KullaniciId, YoklamaDurumu.Var);
                BugunYoklamaVerildi = true;
                Yukle();
            }
            catch { }
        }
    }
}
