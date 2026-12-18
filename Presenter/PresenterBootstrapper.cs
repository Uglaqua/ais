using AppModel;
using Ninject;
using Shared;

namespace Presenter
{
    public static class PresenterBootstrapper
    {
        public static StepPresenter Initialize(IKernel kernel, IView view)
        {
            kernel.Bind<IModel>().To<StepModel>();
            IModel model = kernel.Get<IModel>();
            return new StepPresenter(view, model);
        }
    }
}
