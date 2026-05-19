using AutoMapper;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.BusinessLayer.Abstract;
using YurtOtomasyonu.EntityLayer.Enum;
using YurtOtomasyonu.WPF.Commands;
using YurtOtomasyonu.WPF.Models;
using YurtOtomasyonu.WPF.ViewModels.Base;

namespace YurtOtomasyonu.WPF.ViewModels.OgrenciViewModels
{
    public class OgrenciPanelViewModel : BaseViewModel
    {
        private readonly IKayitService _kayitService;
        private readonly IYoklamaService _yoklamaService;
        private readonly IOdaService _odaService;
        private readonly IMapper _mapper;

        private OdaKayitModel? _mevcutKayit;
        private ObservableCollection<OdaModel> _bosOdalar = new();
        private ObservableCollection<YoklamaModel> _yoklamalarim = new();
        private OdaModel? _seciliOda;
        private string _mesaj = string.Empty;
        private bool _bugunYoklamaVerildi;

        public OdaKayitModel? MevcutKayit
        {
            get => _mevcutKayit;
            set => SetProperty(ref _mevcutKayit, value);
        }

        public ObservableCollection<OdaModel> BosOdalar
        {
            get => _bosOdalar;
            set => SetProperty(ref _bosOdalar, value);
        }

        public ObservableCollection<YoklamaModel> Yoklamalarim
        {
            get => _yoklamalarim;
            set => SetProperty(ref _yoklamalarim, value);
        }

        public OdaModel? SeciliOda
        {
            get => _seciliOda;
            set => SetProperty(ref _seciliOda, value);
        }

        public string Mesaj { get => _mesaj; set => SetProperty(ref _mesaj, value); }

        public bool BugunYoklamaVerildi
        {
            get => _bugunYoklamaVerildi;
            set => SetProperty(ref _bugunYoklamaVerildi, value);
        }

        public RelayCommand YukleCommand { get; }
        public RelayCommand OdaSecCommand { get; }
        public RelayCommand OdaBirakCommand { get; }
        public RelayCommand YoklamaVerCommand { get; }

        private int KullaniciId => SessionModel.Current!.KullaniciId;

        public OgrenciPanelViewModel(IKayitService kayitService, IYoklamaService yoklamaService,
            IOdaService odaService, IMapper mapper)
        {
            _kayitService = kayitService;
            _yoklamaService = yoklamaService;
            _odaService = odaService;
            _mapper = mapper;

            YukleCommand = new RelayCommand(Yukle);
            OdaSecCommand = new RelayCommand(OdaSec, () => SeciliOda != null && MevcutKayit == null);
            OdaBirakCommand = new RelayCommand(OdaBirak, () => MevcutKayit != null);
            YoklamaVerCommand = new RelayCommand(YoklamaVer, () => !BugunYoklamaVerildi);

            Yukle();
        }

        public void Yukle()
        {
            try
            {
                var kayit = _kayitService.GetOgrenciKaydi(KullaniciId);
                MevcutKayit = kayit != null ? _mapper.Map<OdaKayitModel>(kayit) : null;

                BosOdalar = new ObservableCollection<OdaModel>(
                    _mapper.Map<IEnumerable<OdaModel>>(_odaService.GetBosOdalar()));

                var yoklamalar = _yoklamaService.GetOgrenciYoklamalar(KullaniciId);
                Yoklamalarim = new ObservableCollection<YoklamaModel>(
                    _mapper.Map<IEnumerable<YoklamaModel>>(yoklamalar));

                BugunYoklamaVerildi = _yoklamaService.BugunYoklamaVerildiMi(KullaniciId);
            }
            catch (Exception ex) { Mesaj = ex.Message; }
        }

        private void OdaSec()
        {
            if (SeciliOda == null) return;
            try
            {
                _kayitService.OdaAta(KullaniciId, SeciliOda.Id);
                Mesaj = $"Oda {SeciliOda.OdaNo} basariyla secildi.";
                Yukle();
            }
            catch (Exception ex) { Mesaj = ex.Message; }
        }

        private void OdaBirak()
        {
            try
            {
                _kayitService.OdaBirak(KullaniciId);
                Mesaj = "Odadan basariyla cikis yapildi.";
                Yukle();
            }
            catch (Exception ex) { Mesaj = ex.Message; }
        }

        private void YoklamaVer()
        {
            try
            {
                _yoklamaService.YoklamaAl(KullaniciId, YoklamaDurumu.Var);
                BugunYoklamaVerildi = true;
                Mesaj = $"Bugun {DateTime.Today:dd.MM.yyyy} icin yoklama verildi.";
                Yukle();
            }
            catch (Exception ex) { Mesaj = ex.Message; }
        }
    }
}
