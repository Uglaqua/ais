using System;
using AppModel;

namespace ViewModel
{
    public class ViewModelManager
    {
        private readonly IModel _model;

        public event Action<StepViewModel> ViewModelReady;

        public ViewModelManager(IModel model)
        {
            _model = model;
        }

        public void Initialize()
        {
            var viewModel = new StepViewModel(_model);
            viewModel.LoadRecords();
            ViewModelReady?.Invoke(viewModel);
        }
    }
}
