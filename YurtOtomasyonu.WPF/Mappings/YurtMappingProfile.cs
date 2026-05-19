using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.EntityLayer;
using YurtOtomasyonu.WPF.Models;

namespace YurtOtomasyonu.WPF.Mappings
{
    public class YurtMappingProfile : Profile
    {
        public YurtMappingProfile()
        {
            // Kullanici → KullaniciModel
            CreateMap<Kullanici, KullaniciModel>()
                .ForMember(d => d.TamAd, o => o.MapFrom(s => $"{s.Ad} {s.Soyad}"));

            // KullaniciModel → Kullanici (ReverseMap yerine ayrı tanım — expression tree sorunu çözülür)
            CreateMap<KullaniciModel, Kullanici>()
                .ForMember(d => d.Ad, o => o.MapFrom<AdResolver>())
                .ForMember(d => d.Soyad, o => o.MapFrom<SoyadResolver>())
                .ForMember(d => d.Parola, o => o.Ignore())
                .ForMember(d => d.KayitTarihi, o => o.Ignore())
                .ForMember(d => d.OdaKayit, o => o.Ignore())
                .ForMember(d => d.Yoklamalar, o => o.Ignore());

            // Oda
            CreateMap<Oda, OdaModel>()
                .ForMember(d => d.DolulukYuzdesi,
                    o => o.MapFrom(s => s.KapasiTe > 0
                        ? (double)s.MevcutDoluluk / s.KapasiTe * 100 : 0))
                .ReverseMap();

            // OdaKayit
            CreateMap<OdaKayit, OdaKayitModel>()
                .ForMember(d => d.OgrenciAdi,
                    o => o.MapFrom(s => s.Kullanici != null
                        ? $"{s.Kullanici.Ad} {s.Kullanici.Soyad}" : string.Empty))
                .ForMember(d => d.OdaNo,
                    o => o.MapFrom(s => s.Oda != null ? s.Oda.OdaNo : string.Empty))
                .ReverseMap();

            // Yoklama
            CreateMap<Yoklama, YoklamaModel>()
                .ForMember(d => d.OgrenciAdi,
                    o => o.MapFrom(s => s.Kullanici != null
                        ? $"{s.Kullanici.Ad} {s.Kullanici.Soyad}" : string.Empty))
                .ReverseMap();
        }
    }

    // ── Resolvers: expression tree dışında normal metot olarak çalışır ──

    public class AdResolver : IValueResolver<KullaniciModel, Kullanici, string>
    {
        public string Resolve(KullaniciModel src, Kullanici dest, string destMember, ResolutionContext ctx)
        {
            if (string.IsNullOrWhiteSpace(src.TamAd)) return string.Empty;
            return src.TamAd.Split(' ')[0];
        }
    }

    public class SoyadResolver : IValueResolver<KullaniciModel, Kullanici, string>
    {
        public string Resolve(KullaniciModel src, Kullanici dest, string destMember, ResolutionContext ctx)
        {
            if (string.IsNullOrWhiteSpace(src.TamAd)) return string.Empty;
            var parcalar = src.TamAd.Split(' ');
            return parcalar.Length > 1
                ? string.Join(" ", parcalar.Skip(1))
                : string.Empty;
        }
    }
}
