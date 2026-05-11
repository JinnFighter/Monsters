using System;
using System.Collections.Generic;
using Cheats;
using Client.Config;
using Common;
using Common.Audio;
using Common.Progressions;
using Common.Timers;
using Cysharp.Threading.Tasks;
using Input;
using Logic;
using Logic.NodeLogic;
using SmoothieUi;
using UnityEngine;
using VContainer;

namespace Init
{
    public class GameLifetimeScope : BaseLifetimeScope
    {
        [SerializeField] private InputService _inputService;
        [SerializeField] private LoadingService _loadingService;
        [SerializeField] private SmoothieInstance smoothieUi;
        [SerializeField] private DebugCheatsService _debugCheatsService;
        [SerializeField] private AudioService _audioService;
        [SerializeField] private TimerService _timerService;

        [SerializeField] private string _firstScene = "MainMenu";

        private List<Func<UniTask>> _initSteps;

        protected override async void OnStart()
        {
            _initSteps = new List<Func<UniTask>>
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                ShowCheatsStep,
#endif
            };

            foreach (var step in _initSteps) await step();
        }

        protected override void OnStop()
        {
        }

        protected override void RegisterLibraries(IContainerBuilder builder)
        {
        }

        protected override void RegisterServices(IContainerBuilder builder)
        {
            builder.Register<IGameStarter, GameStarter>(Lifetime.Singleton);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            builder.RegisterInstance<IDebugCheatsService>(_debugCheatsService);
#endif
            builder.RegisterInstance<IInputService>(_inputService);
            builder.Register<IGameConfigService, GameConfigService>(Lifetime.Singleton);
            builder.RegisterInstance(smoothieUi);
            builder.RegisterInstance(_loadingService);
            builder.Register<IProgressionService, ProgressionService>(Lifetime.Singleton);
            builder.RegisterInstance(_timerService).As<ITimerService>();

            builder.Register<INodeLogicPool, NodeLogicPool>(Lifetime.Scoped);

            builder.RegisterInstance<IAudioService>(_audioService);
        }

        protected override async UniTask InitServices()
        {
            Container.Resolve<IGameConfigService>().Initialize();
            Container.Resolve<IProgressionService>().Initialize();
            Container.Resolve<INodeLogicPool>().Initialize();
            Container.Resolve<SmoothieInstance>().Init();
        }

        protected override async UniTask TerminateServices()
        {
            Container.Resolve<SmoothieInstance>().Terminate();
            Container.Resolve<IProgressionService>().Terminate();
            Container.Resolve<INodeLogicPool>().Terminate();
            Container.Resolve<IGameConfigService>().Terminate();
        }

        private async UniTask ShowCheatsStep()
        {
            _debugCheatsService.ShowStartDebugPanel();
            await UniTask.WaitUntil(() => !_debugCheatsService.IsStartDebugOpen);
        }
    }
}