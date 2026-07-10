using R3;

namespace Covagame.AtomicDesign.UI2d
{
    public sealed class ToggleViewHubProperty : IToggleViewHubProperty
    {
        private readonly CompositeDisposable _disposable = new();
        private readonly ReactiveProperty<bool> _isOn = new(false);
        private readonly ReactiveProperty<bool> _isEnabled = new(true);
        private readonly Subject<bool> _onValueChanged = new();

        public ToggleViewHubProperty()
        {
            _isOn.AddTo(_disposable);
            _isEnabled.AddTo(_disposable);
            _onValueChanged.AddTo(_disposable);
        }

        ReactiveProperty<bool> IToggleViewHubProperty.IsOn => _isOn;
        ReactiveProperty<bool> IToggleViewHubProperty.IsEnabled => _isEnabled;
        Observable<bool> IToggleViewHubProperty.OnValueChanged => _onValueChanged;

        void IToggleViewHubProperty.RequestSetIsOn(bool isOn)
        {
            _isOn.Value = isOn;
            _onValueChanged.OnNext(isOn);
        }

        public void Dispose()
        {
            _disposable.Dispose();
        }
    }
}
