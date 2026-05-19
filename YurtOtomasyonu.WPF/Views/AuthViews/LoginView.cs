using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using YurtOtomasyonu.WPF.ViewModels.AdminViewModels;

namespace YurtOtomasyonu.WPF.Views.AuthViews
{
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
        }

        // Parola güvenli şekilde PasswordBox'tan alınır
        private void ParolaBox_PasswordChanged(object sender, System.Windows.RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel vm)
                vm.Parola = ParolaBox.Password;
        }
    }
}
