using DataLayer;
using Ninject.Modules;
using BusinessLogical;
using Model;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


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
