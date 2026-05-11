using System;
using System.Collections.Generic;
using SmoothieUi;
using UnityEngine;
using VContainer;

namespace Ui
{
    public class UiListenerSettings : MonoBehaviour
    {
        [Inject] private readonly IObjectResolver _objectResolver;
        private readonly Dictionary<ListenerSettings, IUiListener> _listeners = new();
        [field: SerializeField] public List<ListenerSettings> Listeners { get; private set; }

        public void Initialize()
        {
            foreach (var listenerSetting in Listeners)
            {
                var listener = Activator.CreateInstance(listenerSetting.Listener.GetType()) as UiListenerBase;
                _objectResolver.Inject(listener);
                _listeners.Add(listenerSetting, listener);
                listener.Start();
            }
        }

        public void Terminate()
        {
            foreach (var listenerSetting in Listeners)
            {
                _listeners[listenerSetting].Stop();
                _listeners.Remove(listenerSetting);
            }
        }
    }
}