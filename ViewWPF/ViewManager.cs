using System.Windows;
using ViewModel;

namespace ViewWPF
{
    public class ViewManager
    {
        public void Show(StepViewModel viewModel)
        {
            var view = new StepView();
            view.Bind(viewModel);
            viewModel.ConfirmDelete = id => MessageBox.Show(view,
                "Удалить запись № " + id + "?", "Удаление записи",
                MessageBoxButton.YesNo, MessageBoxImage.Question,
                MessageBoxResult.No) == MessageBoxResult.Yes;

            Application.Current.MainWindow = view;
            view.Show();
        }
    }
}
