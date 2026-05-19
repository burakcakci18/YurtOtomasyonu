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
    public class OdaYonetimViewModel : BaseViewModel
    {
        private readonly IOdaService _odaService;
        private readonly IKayitService _kayitService;
        private readonly IMapper _mapper;

        private ObservableCollection<OdaModel> _odalar = new();
        private OdaModel? _seciliOda;
        private string _mesaj = string.Empty;

        private string _odaNo = string.Empty;
        private int _kat = 1;
        private OdaTipi _odaTipi = OdaTipi.Iki;
        private int _kapasite = 2;
        private string? _aciklama;
        private bool _duzenlemeModu;

        public ObservableCollection<OdaModel> Odalar
        {
            get => _odalar;
            set => SetProperty(ref _odalar, value);
        }

        public OdaModel? SeciliOda
        {
            get => _seciliOda;
            set { SetProperty(ref _seciliOda, value); FormDoldur(); }
        }

        public string OdaNo { get => _odaNo; set => SetProperty(ref _odaNo, value); }
        public int Kat { get => _kat; set => SetProperty(ref _kat, value); }
        public OdaTipi OdaTipi { get => _odaTipi; set => SetProperty(ref _odaTipi, value); }
        public int Kapasite { get => _kapasite; set => SetProperty(ref _kapasite, value); }
        public string? Aciklama { get => _aciklama; set => SetProperty(ref _aciklama, value); }
        public bool DuzenlemeModu { get => _duzenlemeModu; set => SetProperty(ref _duzenlemeModu, value); }
        public string Mesaj { get => _mesaj; set => SetProperty(ref _mesaj, value); }

        public IEnumerable<OdaTipi> OdaTipleri => Enum.GetValues<OdaTipi>();

        public RelayCommand YukleCommand { get; }
        public RelayCommand KaydetCommand { get; }
        public RelayCommand YeniCommand { get; }
        public RelayCommand SilCommand { get; }

        public OdaYonetimViewModel(IOdaService odaService, IKayitService kayitService, IMapper mapper)
        {
            _odaService = odaService;
            _kayitService = kayitService;
            _mapper = mapper;

            YukleCommand = new RelayCommand(Yukle);
            KaydetCommand = new RelayCommand(Kaydet);
            YeniCommand = new RelayCommand(Yeni);
            // Sil: sadece oda seçili olsun yeter, DuzenlemeModu kontrolü kaldırıldı
            SilCommand = new RelayCommand(Sil, () => SeciliOda != null);
            Yukle();
        }

        public void Yukle()
        {
            try
            {
                var odalar = _odaService.GetAllOdalar()
                    .Where(o => o.AktifMi)
                    .ToList();

                // Aktif kayıtlardan doluluk hesapla
                var aktifKayitlar = _kayitService.GetAktifKayitlar()
                    .Where(k => k.Kullanici != null && k.Kullanici.AktifMi)
                    .ToList();

                var dolulukMap = aktifKayitlar
                    .GroupBy(k => k.OdaId)
                    .ToDictionary(g => g.Key, g => g.Count());

                var models = _mapper.Map<List<OdaModel>>(odalar);
                foreach (var model in models)
                {
                    model.MevcutDoluluk = dolulukMap.TryGetValue(model.Id, out var sayi) ? sayi : 0;
                    model.DolulukYuzdesi = model.KapasiTe > 0
                        ? (double)model.MevcutDoluluk / model.KapasiTe * 100 : 0;

                    // Durumu da doluluktan hesapla, DB'deki değere güvenme
                    model.OdaDurumu = model.MevcutDoluluk >= model.KapasiTe
                        ? OdaDurumu.Dolu : OdaDurumu.Bos;
                }

                Odalar = new ObservableCollection<OdaModel>(models);
                Mesaj = string.Empty;
            }
            catch (Exception ex) { Mesaj = ex.Message; }
        }

        private void FormDoldur()
        {
            if (SeciliOda == null) return;
            OdaNo = SeciliOda.OdaNo;
            Kat = SeciliOda.Kat;
            OdaTipi = SeciliOda.OdaTipi;
            Kapasite = SeciliOda.KapasiTe;
            Aciklama = SeciliOda.Aciklama;
            DuzenlemeModu = true;
        }

        private void Yeni()
        {
            SeciliOda = null;
            OdaNo = string.Empty;
            Kat = 1;
            OdaTipi = OdaTipi.Iki;
            Kapasite = 2;
            Aciklama = null;
            DuzenlemeModu = false;
        }

        private void Kaydet()
        {
            try
            {
                if (DuzenlemeModu && SeciliOda != null)
                {
                    var oda = _mapper.Map<Oda>(SeciliOda);
                    oda.OdaNo = OdaNo;
                    oda.Kat = Kat;
                    oda.OdaTipi = OdaTipi;
                    oda.KapasiTe = Kapasite;
                    oda.Aciklama = Aciklama;
                    _odaService.OdaGuncelle(oda);
                    Mesaj = "Oda güncellendi.";
                }
                else
                {
                    _odaService.OdaEkle(new Oda
                    {
                        OdaNo = OdaNo,
                        Kat = Kat,
                        OdaTipi = OdaTipi,
                        KapasiTe = Kapasite,
                        Aciklama = Aciklama,
                        AktifMi = true
                    });
                    Mesaj = "Oda eklendi.";
                }
                Yukle();
                Yeni();
            }
            catch (Exception ex) { Mesaj = ex.Message; }
        }

        private void Sil()
        {
            if (SeciliOda == null) return;
            try
            {
                _odaService.OdaSil(SeciliOda.Id);
                Mesaj = "Oda silindi.";
                Yukle();
                Yeni();
            }
            catch (Exception ex) { Mesaj = ex.Message; }
        }
    }
}
