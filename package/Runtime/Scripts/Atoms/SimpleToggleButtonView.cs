using Covagame.LVH.Common;
using R3;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UI;

namespace Covagame.AtomicDesign.UI2d
{
    public sealed class SimpleToggleButtonView : MonoBehaviour, IView<IToggleViewHubProperty>
    {
        [SerializeField] private Toggle _toggle;
        [SerializeField] private RectTransform _knob;
        [SerializeField] private float _offPositionX = -17f;
        [SerializeField] private float _onPositionX = 17f;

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
            var knob = transform.Find("Knob");
            _knob = knob != null ? knob as RectTransform : null;
        }

        private void Awake()
        {
            if (_toggle == null)
            {
                TryGetComponent(out _toggle);
            }

            Assert.IsNotNull(_toggle, $"[{nameof(SimpleToggleButtonView)}] {nameof(_toggle)} is null.");
            Assert.IsNotNull(_knob, $"[{nameof(SimpleToggleButtonView)}] {nameof(_knob)} is null.");
            UpdateVisuals(_toggle.isOn);
        }

        private void OnDestroy()
        {
            Dispose();
        }

        void IView<IToggleViewHubProperty>.Bind(IToggleViewHubProperty property)
        {
            Unbind();
            _property = property;
            _toggle.onValueChanged.AddListener(OnToggleValueChanged);
            _property.IsOn
                .Subscribe(isOn =>
                {
                    _toggle.SetIsOnWithoutNotify(isOn);
                    UpdateVisuals(isOn);
                })
                .AddTo(_bindingDisposable);
            _property.IsEnabled
                .Subscribe(isEnabled => _toggle.interactable = isEnabled)
                .AddTo(_bindingDisposable);
        }

        private void OnToggleValueChanged(bool isOn)
        {
            UpdateVisuals(isOn);
            _property?.RequestSetIsOn(isOn);
        }

        private void UpdateVisuals(bool isOn)
        {
            if (_knob == null)
            {
                return;
            }

            var position = _knob.anchoredPosition;
            position.x = isOn ? _onPositionX : _offPositionX;
            _knob.anchoredPosition = position;
        }

        private void Unbind()
        {
            if (_toggle != null)
            {
                _toggle.onValueChanged.RemoveListener(OnToggleValueChanged);
            }

            _property = null;
            _bindingDisposable.Dispose();
            _bindingDisposable = new CompositeDisposable();
        }
    }
}
