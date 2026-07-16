using Covagame.LVH.Common;
using R3;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UI;

namespace Covagame.AtomicDesign.UI2d
{
    public sealed class SimpleRadioButtonView : MonoBehaviour, IView<IToggleViewHubProperty>
    {
        [SerializeField] private Toggle _toggle;
        private CompositeDisposable _bindingDisposable = new();
        private IToggleViewHubProperty _property;

        public void Dispose()
        {
            Unbind();
            _bindingDisposable.Dispose();
        }

        private void Reset()
        {
            TryGetComponent(out _toggle);
        }

        private void Awake()
        {
            if (_toggle == null)
            {
                TryGetComponent(out _toggle);
            }

            Assert.IsNotNull(_toggle, $"[{nameof(SimpleRadioButtonView)}] {nameof(_toggle)} is null.");
        }

        private void OnDestroy()
        {
            Dispose();
        }

        void IView<IToggleViewHubProperty>.Bind(IToggleViewHubProperty property)
        {
            Unbind();
            _property = property;
            _toggle.onValueChanged.AddListener(_property.RequestSetIsOn);
            _property.IsOn
                .Subscribe(isOn => _toggle.SetIsOnWithoutNotify(isOn))
                .AddTo(_bindingDisposable);
            _property.IsEnabled
                .Subscribe(isEnabled => _toggle.interactable = isEnabled)
                .AddTo(_bindingDisposable);
        }

        private void Unbind()
        {
            if (_toggle != null && _property != null)
            {
                _toggle.onValueChanged.RemoveListener(_property.RequestSetIsOn);
            }

            _property = null;
            _bindingDisposable.Dispose();
            _bindingDisposable = new CompositeDisposable();
        }
    }
}
