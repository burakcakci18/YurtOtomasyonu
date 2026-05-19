using AutoMapper;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.BusinessLayer.Abstract;
using YurtOtomasyonu.EntityLayer;
using YurtOtomasyonu.EntityLayer.Enum;
using YurtOtomasyonu.WPF.Commands;
using YurtOtomasyonu.WPF.Models;
using YurtOtomasyonu.WPF.ViewModels.Base;

namespace YurtOtomasyonu.WPF.ViewModels.AdminViewModels
{
    public class YoklamaViewModel : BaseViewModel
    {
        private readonly IYoklamaService _yoklamaService;
        private readonly IKullaniciService _kullaniciService;
        private readonly IMapper _mapper;

        private ObservableCollection<YoklamaModel> _yoklamalar = new();
        private DateTime _seciliTarih = DateTime.Today;
        private string _mesaj = string.Empty;
        private bool _bugunYoklamaAlindi;
        private ObservableCollection<TopluYoklamaItem> _topluYoklama = new();

        public ObservableCollection<YoklamaModel> Yoklamalar
        {
            get => _yoklamalar;
            set => SetProperty(ref _yoklamalar, value);
        }

        public DateTime SeciliTarih
        {
            get => _seciliTarih;
            set { SetProperty(ref _seciliTarih, value); Yukle(); }
        }

        public string Mesaj
        {
            get => _mesaj;
            set => SetProperty(ref _mesaj, value);
        }

        // Bugün için yoklama zaten alınmış mı
        public bool BugunYoklamaAlindi
        {
            get => _bugunYoklamaAlindi;
            set
            {
                SetProperty(ref _bugunYoklamaAlindi, value);
                OnPropertyChanged(nameof(PanelBaslik));
                OnPropertyChanged(nameof(KaydetButonMetni));
            }
        }

        // Bugünse "Düzenle", değilse "Kaydet"
        public string PanelBaslik => BugunYoklamaAlindi ? "Bugün Yoklamasını Düzenle" : "Toplu Yoklama Al";
        public string KaydetButonMetni => BugunYoklamaAlindi ? "💾  Güncelle" : "💾  Tümünü Kaydet";

        public ObservableCollection<TopluYoklamaItem> TopluYoklamaListesi
        {
            get => _topluYoklama;
            set => SetProperty(ref _topluYoklama, value);
        }

        public RelayCommand YukleCommand { get; }
        public RelayCommand TopluKaydetCommand { get; }

        public YoklamaViewModel(IYoklamaService yoklamaService,
            IKullaniciService kullaniciService, IMapper mapper)
        {
            _yoklamaService = yoklamaService;
            _kullaniciService = kullaniciService;
            _mapper = mapper;

            YukleCommand = new RelayCommand(Yukle);
            TopluKaydetCommand = new RelayCommand(TopluKaydetVeyaGuncelle);
            Yukle();
        }

        public void Yukle()
        {
            try
            {
                var list = _yoklamaService.GetTarihYoklamalar(SeciliTarih);
                Yoklamalar = new ObservableCollection<YoklamaModel>(
                    _mapper.Map<IEnumerable<YoklamaModel>>(list));

                // Bugün yoklama alınmış mı — Entity'den Model'e map et
                var bugunKayitlarEntity = _yoklamaService.GetTarihYoklamalar(DateTime.Today).ToList();
                var bugunKayitlar = _mapper.Map<List<YoklamaModel>>(bugunKayitlarEntity);

                BugunYoklamaAlindi = bugunKayitlar.Any();

                TopluYoklamaHazirla(bugunKayitlar);

                Mesaj = string.Empty;
            }
            catch (Exception ex) { Mesaj = ex.Message; }
        }

        private void TopluYoklamaHazirla(List<YoklamaModel> bugunKayitlar)
        {
            try
            {
                // Sadece aktif öğrenciler
                var ogrenciler = _kullaniciService.GetAllOgrenciler()
                    .Where(o => o.AktifMi)
                    .ToList();

                TopluYoklamaListesi = new ObservableCollection<TopluYoklamaItem>(
                    ogrenciler.Select(o =>
                    {
                        // Bugün kayıt varsa mevcut durumu getir, yoksa varsayılan Var
                        var mevcutYoklama = bugunKayitlar
                            .FirstOrDefault(y => y.KullaniciId == o.Id);

                        return new TopluYoklamaItem
                        {
                            KullaniciId = o.Id,
                            YoklamaId = mevcutYoklama?.Id ?? 0,
                            TamAd = $"{o.Ad} {o.Soyad}",
                            Durum = mevcutYoklama != null
                                ? mevcutYoklama.Durum
                                : YoklamaDurumu.Var
                        };
                    }));
            }
            catch { }
        }

        private void TopluKaydetVeyaGuncelle()
        {
            if (BugunYoklamaAlindi)
                TopluGuncelle();
            else
                TopluKaydet();
        }

        private void TopluKaydet()
        {
            try
            {
                var liste = TopluYoklamaListesi.Select(x => (x.KullaniciId, x.Durum));
                _yoklamaService.TopluYoklamaAl(liste);
                Mesaj = $"{DateTime.Today:dd.MM.yyyy} için yoklama kaydedildi.";
                Yukle();
            }
            catch (Exception ex) { Mesaj = ex.Message; }
        }

        private void TopluGuncelle()
        {
            try
            {
                foreach (var item in TopluYoklamaListesi)
                {
                    if (item.YoklamaId > 0)
                    {
                        // new Yoklama yerine sadece güncelle
                        _yoklamaService.YoklamaGuncelle(new Yoklama
                        {
                            Id = item.YoklamaId,
                            KullaniciId = item.KullaniciId,
                            Tarih = DateTime.Today,
                            Durum = item.Durum,
                            KayitZamani = DateTime.Now
                        });
                    }
                    else
                    {
                        _yoklamaService.YoklamaAl(item.KullaniciId, item.Durum);
                    }
                }
                Mesaj = $"{DateTime.Today:dd.MM.yyyy} yoklaması güncellendi.";
                Yukle();
            }
            catch (Exception ex) { Mesaj = ex.Message; }
        }
    }

    public class TopluYoklamaItem : BaseViewModel
    {
        private YoklamaDurumu _durum = YoklamaDurumu.Var;
        public int KullaniciId { get; set; }
        public int YoklamaId { get; set; } // güncelleme için Id tut
        public string TamAd { get; set; } = string.Empty;
        public YoklamaDurumu Durum { get => _durum; set => SetProperty(ref _durum, value); }
    }
}
