using DataLayer;
using Ninject.Modules;
using Model;

namespace BusinessLogical
{
    public class SimpleConfigModule : NinjectModule
    {
        public override void Load()
        {
            Bind<IRepository<StepRecord>>().To<EntityRepository<StepRecord>>().InSingletonScope();
            Bind<IStepCrudService>().To<StepCrudService>().InSingletonScope();
            Bind<IStepBusinessService>().To<StepBusinessService>().InSingletonScope();
        }
    }
}
