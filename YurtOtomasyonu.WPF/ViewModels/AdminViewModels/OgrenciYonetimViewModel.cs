using AutoMapper;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.BusinessLayer.Abstract;
using YurtOtomasyonu.BusinessLayer.Concrete;
using YurtOtomasyonu.WPF.Commands;
using YurtOtomasyonu.WPF.Models;
using YurtOtomasyonu.WPF.ViewModels.Base;

namespace YurtOtomasyonu.WPF.ViewModels.AdminViewModels
{
    public class OgrenciYonetimViewModel : BaseViewModel
    {
        private readonly IKullaniciService _kullaniciService;
        private readonly IKayitService _kayitService;
        private readonly IMapper _mapper;

        private ObservableCollection<KullaniciModel> _ogrenciler = new();
        private KullaniciModel? _seciliOgrenci;
        private string _aramaTerimi = string.Empty;
        private string _mesaj = string.Empty;
        private List<KullaniciModel> _tumOgrenciler = new(); // arama için cache

        public ObservableCollection<KullaniciModel> Ogrenciler
        {
            get => _ogrenciler;
            set => SetProperty(ref _ogrenciler, value);
        }

        public KullaniciModel? SeciliOgrenci
        {
            get => _seciliOgrenci;
            set => SetProperty(ref _seciliOgrenci, value);
        }

        public string AramaTerimi
        {
            get => _aramaTerimi;
            set { SetProperty(ref _aramaTerimi, value); Ara(); }
        }

        public string Mesaj
        {
            get => _mesaj;
            set => SetProperty(ref _mesaj, value);
        }

        public RelayCommand YukleCommand { get; }
        public RelayCommand OgrenciSilCommand { get; }

        public OgrenciYonetimViewModel(IKullaniciService kullaniciService, IKayitService kayitService, IMapper mapper)
        {
            _kullaniciService = kullaniciService;
            _kayitService = kayitService;
            _mapper = mapper;
            YukleCommand = new RelayCommand(Yukle);
            OgrenciSilCommand = new RelayCommand(OgrenciSil, () => SeciliOgrenci != null);
            Yukle();
        }

        public void Yukle()
        {
            try
            {
                var list = _kullaniciService.GetAllOgrenciler()
                    .Where(k => k.AktifMi);

                // Aktif kayıtları çek, oda bilgisini buradan al
                var aktifKayitlar = _kayitService.GetAktifKayitlar().ToList();

                _tumOgrenciler = list.Select(k =>
                {
                    var model = _mapper.Map<KullaniciModel>(k);
                    // Öğrencinin aktif kaydındaki oda numarasını bul
                    var kayit = aktifKayitlar.FirstOrDefault(ak => ak.KullaniciId == k.Id);
                    model.OdaNo = kayit?.Oda?.OdaNo ?? "—";
                    return model;
                }).ToList();

                Mesaj = string.Empty;
                Ara();
            }
            catch (Exception ex) { Mesaj = ex.Message; }
        }

        private void Ara()
        {
            if (string.IsNullOrWhiteSpace(AramaTerimi))
            {
                Ogrenciler = new ObservableCollection<KullaniciModel>(_tumOgrenciler);
            }
            else
            {
                var filtre = _tumOgrenciler.Where(o =>
                    o.TamAd.Contains(AramaTerimi, StringComparison.OrdinalIgnoreCase) ||
                    o.KullaniciAdi.Contains(AramaTerimi, StringComparison.OrdinalIgnoreCase));
                Ogrenciler = new ObservableCollection<KullaniciModel>(filtre);
            }
        }

        private void OgrenciSil()
        {
            if (SeciliOgrenci == null) return;
            try
            {
                _kullaniciService.OgrenciSil(SeciliOgrenci.Id);
                Mesaj = "Öğrenci başarıyla silindi.";
                Yukle();
            }
            catch (Exception ex) { Mesaj = ex.Message; }
        }
    }
}
