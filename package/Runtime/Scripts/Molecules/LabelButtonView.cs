using Covagame.LVH.Common;
using R3;
using UnityEngine;
using UnityEngine.Assertions;


namespace Covagame.AtomicDesign.UI2d
{
    public sealed class LabelButtonView : MonoBehaviour, IView<ILabelButtonViewHubProperty>
    {
        [SerializeField] private CommonButtonView _buttonView;
        [SerializeField] private CommonLabelView _labelView;
        private CompositeDisposable _bindingDisposable = new();
        private ILabelButtonViewHubProperty _property;

        public void Dispose() => _bindingDisposable?.Dispose();

        private void Awake()
        {
            Assert.IsNotNull(_buttonView, "[LabelButtonView] _button is null.");
            Assert.IsNotNull(_labelView, "[LabelButtonView] _label is null.");
        }

        private void OnDestroy()
        {
            Dispose();
        }

        private void Reset()
        {
            TryGetComponent(out _buttonView);
            TryGetComponent(out _labelView);
        }
        void IView<ILabelButtonViewHubProperty>.Bind(ILabelButtonViewHubProperty property)
        {
            (_buttonView as IView<IButtonViewHubProperty>)?.Bind(property);
            _buttonView?.AddTo(_bindingDisposable);
            (_labelView as IView<ILabelViewHubProperty>)?.Bind(property);
            _labelView?.AddTo(_bindingDisposable);
        }
    }
}
