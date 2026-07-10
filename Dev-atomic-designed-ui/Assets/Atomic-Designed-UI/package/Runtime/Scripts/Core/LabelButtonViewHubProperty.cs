using R3;

namespace Covagame.AtomicDesign.UI2d
{
    public sealed class LabelButtonViewHubProperty : ILabelButtonViewHubProperty
    {
        private readonly CompositeDisposable _disposable = new();
        private readonly ReactiveProperty<bool> _isEnabled = new(true);
        private readonly ReactiveProperty<string> _text = new(string.Empty);
        private readonly Subject<Unit> _onClicked = new();

        public LabelButtonViewHubProperty()
        {
            _isEnabled.AddTo(_disposable);
            _text.AddTo(_disposable);
            _onClicked.AddTo(_disposable);
        }

        ReactiveProperty<bool> IButtonViewHubProperty.IsEnabled => _isEnabled;
        Observable<Unit> IButtonViewHubProperty.OnClicked => _onClicked;
        void IButtonViewHubProperty.RequestClick() => _onClicked.OnNext(Unit.Default);
        ReactiveProperty<string> ILabelViewHubProperty.Text => _text;

        public void Dispose()
        {
            _disposable.Dispose();
        }
    }
}
