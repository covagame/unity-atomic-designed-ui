using Covagame.LVH.Common;
using R3;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UI;

namespace Covagame.AtomicDesign.UI2d
{
    public sealed class CommonButtonView : MonoBehaviour, IView<IButtonViewHubProperty>
    {
        [SerializeField] private Button _button;
        private CompositeDisposable _bindingDisposable = new();
        private IButtonViewHubProperty _property;

        public void Dispose()
        {
            Unbind();
            _bindingDisposable.Dispose();
        }

        private void Reset()
        {
            TryGetComponent(out _button);
        }

        private void Awake()
        {
            if (_button == null)
            {
                TryGetComponent(out _button);
            }

            Assert.IsNotNull(_button, "[CommonButtonView] _button is null.");
        }

        private void OnDestroy()
        {
            Dispose();
        }

        void IView<IButtonViewHubProperty>.Bind(IButtonViewHubProperty property)
        {
            Unbind();
            _property = property;
            _button.onClick.AddListener(_property.RequestClick);
            _property.IsEnabled
                .Subscribe(isEnabled => _button.interactable = isEnabled)
                .AddTo(_bindingDisposable);
        }

        private void Unbind()
        {
            if (_button != null && _property != null)
            {
                _button.onClick.RemoveListener(_property.RequestClick);
            }

            _property = null;
            _bindingDisposable.Dispose();
            _bindingDisposable = new CompositeDisposable();
        }
    }
}
