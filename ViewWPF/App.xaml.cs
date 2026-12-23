using System;
using System.IO;
using System.Windows;
using AppModel;
using BusinessLogical;
using Ninject;
using ViewModel;

namespace ViewWPF
{
    public partial class App : Application
    {
        private IKernel _kernel;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            try
            {
                string folder = Path.GetFullPath(Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\DataLayer"));
                AppDomain.CurrentDomain.SetData("DataDirectory", folder);

                _kernel = new StandardKernel(new SimpleConfigModule());
                _kernel.Bind<IModel>().To<StepModel>();

                var manager = new ViewModelManager(_kernel.Get<IModel>());
                var views = new ViewManager();
                manager.ViewModelReady += views.Show;
                manager.Initialize();
            }
            catch (Exception error)
            {
                MessageBox.Show(error.GetBaseException().Message, "Ошибка запуска StepCounter",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown(1);
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _kernel?.Dispose();
            base.OnExit(e);
        }
    }
}
