using AutoMapper;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using YurtOtomasyonu.BusinessLayer.Abstract;
using YurtOtomasyonu.WPF.Commands;
using YurtOtomasyonu.WPF.Models;
using YurtOtomasyonu.WPF.ViewModels.Base;

namespace YurtOtomasyonu.WPF.Views.OgrenciViews
{
    public partial class OgrenciOdaView : UserControl
    {
        private readonly OgrenciOdaViewModel _vm;

        public OgrenciOdaView(OgrenciOdaViewModel vm)
        {
            InitializeComponent();
            _vm = vm;
            DataContext = vm;
            Loaded += (s, e) => _vm.Yukle();
        }

        protected override void OnVisualParentChanged(System.Windows.DependencyObject oldParent)
        {
            base.OnVisualParentChanged(oldParent);
            if (IsLoaded) _vm.Yukle();
        }
    }

    public class OgrenciOdaViewModel : BaseViewModel
    {
        private readonly IKayitService _kayitService;
        private readonly IOdaService _odaService;
        private readonly IMapper _mapper;

        private string _odaNo = "Kayıt Yok";
        private DateTime? _kayitBaslangic;
        private bool _mevcutKayitVar;
        private ObservableCollection<OdaModel> _bosOdalar = new();
        private OdaModel? _seciliOda;
        private string _mesaj = string.Empty;

        public string OdaNo { get => _odaNo; set => SetProperty(ref _odaNo, value); }
        public DateTime? KayitBaslangic { get => _kayitBaslangic; set => SetProperty(ref _kayitBaslangic, value); }
        public bool MevcutKayitVar { get => _mevcutKayitVar; set => SetProperty(ref _mevcutKayitVar, value); }
        public string Mesaj { get => _mesaj; set => SetProperty(ref _mesaj, value); }

        public ObservableCollection<OdaModel> BosOdalar
        {
            get => _bosOdalar;
            set => SetProperty(ref _bosOdalar, value);
        }

        public OdaModel? SeciliOda
        {
            get => _seciliOda;
            set => SetProperty(ref _seciliOda, value);
        }

        public RelayCommand OdaSecCommand { get; }
        public RelayCommand OdaBirakCommand { get; }

        private int KullaniciId => SessionModel.Current!.KullaniciId;

        public OgrenciOdaViewModel(IKayitService kayitService,
            IOdaService odaService, IMapper mapper)
        {
            _kayitService = kayitService;
            _odaService = odaService;
            _mapper = mapper;

            OdaSecCommand = new RelayCommand(OdaSec, () => SeciliOda != null && !MevcutKayitVar);
            OdaBirakCommand = new RelayCommand(OdaBirak, () => MevcutKayitVar);
        }

        public void Yukle()
        {
            try
            {
                var kayit = _kayitService.GetOgrenciKaydi(KullaniciId);
                MevcutKayitVar = kayit != null;
                OdaNo = kayit?.Oda?.OdaNo ?? "Kayıt Yok";
                KayitBaslangic = kayit?.BaslangicTarihi;

                // Sadece aktif ve boş odalar
                BosOdalar = new ObservableCollection<OdaModel>(
                    _mapper.Map<IEnumerable<OdaModel>>(
                        _odaService.GetBosOdalar().Where(o => o.AktifMi)));

                Mesaj = string.Empty;
            }
            catch (Exception ex) { Mesaj = ex.Message; }
        }

        private void OdaSec()
        {
            if (SeciliOda == null) return;
            try
            {
                _kayitService.OdaAta(KullaniciId, SeciliOda.Id);
                Mesaj = $"Oda {SeciliOda.OdaNo} başarıyla seçildi.";
                Yukle();
            }
            catch (Exception ex) { Mesaj = ex.Message; }
        }

        private void OdaBirak()
        {
            try
            {
                _kayitService.OdaBirak(KullaniciId);
                Mesaj = "Odadan başarıyla çıkış yapıldı.";
                Yukle();
            }
            catch (Exception ex) { Mesaj = ex.Message; }
        }
    }
}
