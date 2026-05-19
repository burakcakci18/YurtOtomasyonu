using AutoMapper;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.BusinessLayer.Abstract;
using YurtOtomasyonu.WPF.Commands;
using YurtOtomasyonu.WPF.Models;
using YurtOtomasyonu.WPF.ViewModels.Base;

namespace YurtOtomasyonu.WPF.ViewModels.AdminViewModels
{
    public class KayitYonetimViewModel : BaseViewModel
    {
        private readonly IKayitService _kayitService;
        private readonly IKullaniciService _kullaniciService;
        private readonly IOdaService _odaService;
        private readonly IMapper _mapper;

        private ObservableCollection<OdaKayitModel> _aktifKayitlar = new();
        private ObservableCollection<KullaniciModel> _kaydisizOgrenciler = new();
        private ObservableCollection<OdaModel> _bosOdalar = new();

        // Oda ata için
        private KullaniciModel? _seciliOgrenci;
        private OdaModel? _seciliOda;

        // Odadan çıkar için AYRI seçim
        private OdaKayitModel? _seciliBirakKayit;

        private string _mesaj = string.Empty;

        public ObservableCollection<OdaKayitModel> AktifKayitlar
        {
            get => _aktifKayitlar;
            set => SetProperty(ref _aktifKayitlar, value);
        }

        public ObservableCollection<KullaniciModel> KaydisizOgrenciler
        {
            get => _kaydisizOgrenciler;
            set => SetProperty(ref _kaydisizOgrenciler, value);
        }

        public ObservableCollection<OdaModel> BosOdalar
        {
            get => _bosOdalar;
            set => SetProperty(ref _bosOdalar, value);
        }

        // Oda ata paneli seçimleri
        public KullaniciModel? SeciliOgrenci
        {
            get => _seciliOgrenci;
            set => SetProperty(ref _seciliOgrenci, value);
        }

        public OdaModel? SeciliOda
        {
            get => _seciliOda;
            set => SetProperty(ref _seciliOda, value);
        }

        // Odadan çıkar paneli seçimi — AktifKayitlar listesinden OdaKayitModel
        public OdaKayitModel? SeciliBirakKayit
        {
            get => _seciliBirakKayit;
            set => SetProperty(ref _seciliBirakKayit, value);
        }

        public string Mesaj { get => _mesaj; set => SetProperty(ref _mesaj, value); }

        public RelayCommand YukleCommand { get; }
        public RelayCommand OdaAtaCommand { get; }
        public RelayCommand OdaBirakCommand { get; }

        public KayitYonetimViewModel(IKayitService kayitService,
            IKullaniciService kullaniciService,
            IOdaService odaService,
            IMapper mapper)
        {
            _kayitService = kayitService;
            _kullaniciService = kullaniciService;
            _odaService = odaService;
            _mapper = mapper;

            YukleCommand = new RelayCommand(Yukle);
            OdaAtaCommand = new RelayCommand(OdaAta,
                () => SeciliOgrenci != null && SeciliOda != null);
            OdaBirakCommand = new RelayCommand(OdaBirak,
                () => SeciliBirakKayit != null);
            Yukle();
        }

        public void Yukle()
        {
            try
            {
                // Aktif kayıtlar — sadece aktif öğrencilerin kayıtları
                var kayitlar = _kayitService.GetAktifKayitlar()
                    .Where(k => k.Kullanici != null && k.Kullanici.AktifMi)
                    .ToList();

                AktifKayitlar = new ObservableCollection<OdaKayitModel>(
                    _mapper.Map<IEnumerable<OdaKayitModel>>(kayitlar));

                // Kayıtsız + aktif öğrenciler
                var kayitliIds = kayitlar.Select(k => k.KullaniciId).ToHashSet();
                var kaydisiz = _kullaniciService.GetAllOgrenciler()
                    .Where(o => o.AktifMi && !kayitliIds.Contains(o.Id));
                KaydisizOgrenciler = new ObservableCollection<KullaniciModel>(
                    _mapper.Map<IEnumerable<KullaniciModel>>(kaydisiz));

                // Boş odalar — doluluk aktif kayıtlardan hesaplanıyor
                var dolulukMap = kayitlar
                    .GroupBy(k => k.OdaId)
                    .ToDictionary(g => g.Key, g => g.Count());

                var bosOdaListesi = _odaService.GetAllOdalar()
                    .Where(o => o.AktifMi)
                    .ToList();

                var bosOdaModels = _mapper.Map<List<OdaModel>>(bosOdaListesi);
                foreach (var model in bosOdaModels)
                {
                    model.MevcutDoluluk = dolulukMap.TryGetValue(model.Id, out var sayi) ? sayi : 0;
                    model.DolulukYuzdesi = model.KapasiTe > 0
                        ? (double)model.MevcutDoluluk / model.KapasiTe * 100 : 0;
                }

                // Sadece dolu olmayanları göster
                BosOdalar = new ObservableCollection<OdaModel>(
                    bosOdaModels.Where(o => o.MevcutDoluluk < o.KapasiTe));

                SeciliOgrenci = null;
                SeciliOda = null;
                SeciliBirakKayit = null;
                Mesaj = string.Empty;
            }
            catch (Exception ex) { Mesaj = ex.Message; }
        }

        private void OdaAta()
        {
            if (SeciliOgrenci == null || SeciliOda == null) return;
            try
            {
                _kayitService.OdaAta(SeciliOgrenci.Id, SeciliOda.Id);
                Mesaj = $"{SeciliOgrenci.TamAd} → Oda {SeciliOda.OdaNo} atandı.";
                Yukle();
            }
            catch (Exception ex) { Mesaj = ex.Message; }
        }

        private void OdaBirak()
        {
            if (SeciliBirakKayit == null) return;
            try
            {
                _kayitService.OdaBirak(SeciliBirakKayit.KullaniciId);
                Mesaj = $"{SeciliBirakKayit.OgrenciAdi} odadan çıktı.";
                Yukle();
            }
            catch (Exception ex) { Mesaj = ex.Message; }
        }
    }
}
