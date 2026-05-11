using Cysharp.Threading.Tasks;
using VContainer;
using VContainer.Unity;

namespace Init
{
    public abstract class BaseLifetimeScope : LifetimeScope
    {
        private async void Start()
        {
            await InitServices();
            OnStart();
        }

        protected override async void OnDestroy()
        {
            OnStop();
            await TerminateServices();
            base.OnDestroy();
        }

        protected override void Configure(IContainerBuilder builder)
        {
            RegisterLibraries(builder);
            RegisterServices(builder);
            RegisterHelpers(builder);
        }

        protected virtual void RegisterLibraries(IContainerBuilder builder)
        {
        }

        protected virtual void RegisterServices(IContainerBuilder builder)
        {
        }

        protected virtual void RegisterHelpers(IContainerBuilder builder)
        {
        }

        protected virtual void OnStart()
        {
            
        }

        protected virtual void OnStop()
        {
            
        }

        protected virtual UniTask InitServices()
        {
            return UniTask.CompletedTask;
        }

        protected virtual UniTask TerminateServices()
        {
            return UniTask.CompletedTask;
        }
    }
}