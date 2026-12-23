using System.Windows;
using ViewModel;

namespace ViewWPF
{
    public class BaseView : Window
    {
        public void Bind(BaseViewModel viewModel)
        {
            DataContext = viewModel;
        }
    }
}
