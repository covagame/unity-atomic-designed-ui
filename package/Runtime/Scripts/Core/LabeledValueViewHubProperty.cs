using R3;

namespace Covagame.AtomicDesign.UI2d
{
    public sealed class LabeledValueViewHubProperty : ILabeledValueViewHubProperty
    {
        private readonly CompositeDisposable _disposable = new();
        private readonly ReactiveProperty<string> _label;
        private readonly ReactiveProperty<string> _value;

        public LabeledValueViewHubProperty(string label, string initialValue = "-")
        {
            _label = new ReactiveProperty<string>(label ?? string.Empty);
            _value = new ReactiveProperty<string>(initialValue ?? string.Empty);
            _label.AddTo(_disposable);
            _value.AddTo(_disposable);
        }

        ReadOnlyReactiveProperty<string> ILabeledValueViewHubProperty.Label => _label;
        ReadOnlyReactiveProperty<string> ILabeledValueViewHubProperty.Value => _value;

        void ILabeledValueViewHubProperty.SetValue(string value)
        {
            _value.Value = value ?? string.Empty;
        }

        public void Dispose()
        {
            _disposable.Dispose();
        }
    }
}
