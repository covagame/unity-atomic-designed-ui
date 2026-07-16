using Covagame.LVH.Common;
using R3;
using UnityEngine;
using UnityEngine.Assertions;

namespace Covagame.AtomicDesign.UI2d
{
    public sealed class LabeledValueView : MonoBehaviour, IView<ILabeledValueViewHubProperty>
    {
        [SerializeField] private CommonLabelView _labelView;
        [SerializeField] private CommonLabelView _valueView;

        private CompositeDisposable _bindingDisposable = new();

        public void Dispose()
        {
            _bindingDisposable.Dispose();
            _bindingDisposable = new CompositeDisposable();
        }

        private void Reset()
        {
            ResolveReferences();
        }

        private void Awake()
        {
            ResolveReferences();
            Assert.IsNotNull(_labelView, $"[{nameof(LabeledValueView)}] {nameof(_labelView)} is null.");
            Assert.IsNotNull(_valueView, $"[{nameof(LabeledValueView)}] {nameof(_valueView)} is null.");
        }

        private void OnDestroy()
        {
            Dispose();
        }

        void IView<ILabeledValueViewHubProperty>.Bind(ILabeledValueViewHubProperty property)
        {
            Assert.IsNotNull(property, $"[{nameof(LabeledValueView)}] property is null.");
            Dispose();

            property.Label
                .Subscribe(_labelView.SetText)
                .AddTo(_bindingDisposable);
            property.Value
                .Subscribe(_valueView.SetText)
                .AddTo(_bindingDisposable);
        }

        private void ResolveReferences()
        {
            var labels = GetComponentsInChildren<CommonLabelView>(true);
            foreach (var label in labels)
            {
                if (_labelView == null && label.gameObject.name == "Label")
                {
                    _labelView = label;
                }
                else if (_valueView == null && label.gameObject.name == "Value")
                {
                    _valueView = label;
                }
            }

            _labelView ??= labels.Length > 0 ? labels[0] : null;
            _valueView ??= labels.Length > 1 ? labels[1] : null;
        }
    }
}
