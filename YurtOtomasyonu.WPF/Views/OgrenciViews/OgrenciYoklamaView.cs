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
    public partial class OgrenciYoklamaView : UserControl
    {
        private readonly OgrenciYoklamaViewModel _vm;

        public OgrenciYoklamaView(OgrenciYoklamaViewModel vm)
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

    public class OgrenciYoklamaViewModel : BaseViewModel
    {
        private readonly IYoklamaService _yoklamaService;
        private readonly IMapper _mapper;

        private bool _bugunVerildi;
        private ObservableCollection<YoklamaModel> _tumYoklamalar = new();

        public bool BugunVerildi
        {
            get => _bugunVerildi;
            set => SetProperty(ref _bugunVerildi, value);
        }

        public ObservableCollection<YoklamaModel> TumYoklamalar
        {
            get => _tumYoklamalar;
            set => SetProperty(ref _tumYoklamalar, value);
        }

        public DateTime Bugun => DateTime.Today;

        public RelayCommand YoklamaVerCommand { get; }

        private int KullaniciId => SessionModel.Current!.KullaniciId;

        public OgrenciYoklamaViewModel(IYoklamaService yoklamaService, IMapper mapper)
        {
            _yoklamaService = yoklamaService;
            _mapper = mapper;
            YoklamaVerCommand = new RelayCommand(YoklamaVer, () => !BugunVerildi);
        }

        public void Yukle()
        {
            try
            {
                BugunVerildi = _yoklamaService.BugunYoklamaVerildiMi(KullaniciId);

                var list = _yoklamaService.GetOgrenciYoklamalar(KullaniciId);
                TumYoklamalar = new ObservableCollection<YoklamaModel>(
                    _mapper.Map<IEnumerable<YoklamaModel>>(list));
            }
            catch { }
        }

        private void YoklamaVer()
        {
            try
            {
                _yoklamaService.YoklamaAl(KullaniciId, YoklamaDurumu.Var);
                Yukle();
            }
            catch { }
        }
    }
}
