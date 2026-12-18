using System;
using System.IO;
using System.Windows.Forms;
using BusinessLogical;
using Ninject;
using StepCounterCons;
using WindowsFormsApp1;

namespace Presenter
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            bool console = args.Length > 0 && args[0] == "console";
            string folder = Path.GetFullPath(Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\DataLayer"));
            AppDomain.CurrentDomain.SetData("DataDirectory", folder);

            try
            {
                using (var kernel = new StandardKernel(new SimpleConfigModule()))
                {
                    if (console)
                    {
                        var view = new ConsoleView();
                        PresenterBootstrapper.Initialize(kernel, view);
                        view.Run();
                    }
                    else
                    {
                        Application.EnableVisualStyles();
                        Application.SetCompatibleTextRenderingDefault(false);
                        var view = new Form1();
                        PresenterBootstrapper.Initialize(kernel, view);
                        Application.Run(view);
                    }
                }
            }
            catch (Exception error)
            {
                string message = "Ошибка StepCounter. " + error.GetBaseException().Message;
                if (console)
                    Console.WriteLine(message);
                else
                    MessageBox.Show(message, "Счётчик шагов");
                Environment.ExitCode = 1;
            }
        }
    }
}
