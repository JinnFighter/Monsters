using System;
using SmoothieUi;
using SmoothieUi.MVVM;
using VContainer;

namespace Ui
{
    public class SmoothieUiWrapper : ISmoothieUi
    {
        [Inject] private IObjectResolver _resolver;
        [Inject] private SmoothieInstance _smoothieInstance;

        private UiUiViewModelFactory _uiViewModelFactory;

        public void Init()
        {
            _uiViewModelFactory = new UiUiViewModelFactory(_resolver);
            _smoothieInstance.UiViewModelFactory = _uiViewModelFactory;
        }

        public void Terminate()
        {
        }

        public void Open(string widgetName)
        {
            _smoothieInstance.Open(widgetName);
        }

        public void Close(string widgetName)
        {
            _smoothieInstance.Close(widgetName);
        }
    }

    public class UiUiViewModelFactory : IUiViewModelFactory
    {
        private readonly IObjectResolver _resolver;

        public UiUiViewModelFactory(IObjectResolver resolver)
        {
            _resolver = resolver;
        }

        public IViewModel Create(Type modelType)
        {
            var model = (IViewModel)Activator.CreateInstance(modelType);
            _resolver.Inject(model);
            return model;
        }
    }
}