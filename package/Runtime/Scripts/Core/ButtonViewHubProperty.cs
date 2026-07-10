using R3;

namespace Covagame.AtomicDesign.UI2d
{
    public sealed class ButtonViewHubProperty : IButtonViewHubProperty
    {
        private readonly CompositeDisposable _disposable = new();
        private readonly ReactiveProperty<bool> _isEnabled = new(true);
        private readonly Subject<Unit> _onClicked = new();

        public ButtonViewHubProperty()
        {
            _isEnabled.AddTo(_disposable);
            _onClicked.AddTo(_disposable);
        }

        ReactiveProperty<bool> IButtonViewHubProperty.IsEnabled => _isEnabled;
        Observable<Unit> IButtonViewHubProperty.OnClicked => _onClicked;
        void IButtonViewHubProperty.RequestClick() => _onClicked.OnNext(Unit.Default);

        public void Dispose()
        {
            _disposable.Dispose();
        }
    }
}
