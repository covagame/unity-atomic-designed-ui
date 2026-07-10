using R3;
using UnityEngine;

namespace Covagame.AtomicDesign.UI2d
{
    public sealed class IconButtonViewHubProperty : IIconButtonViewHubProperty
    {
        private readonly CompositeDisposable _disposable = new();
        private readonly ReactiveProperty<bool> _isEnabled = new(true);
        private readonly ReactiveProperty<Sprite> _sprite = new ReactiveProperty<Sprite>(null);
        private readonly ReactiveProperty<Color> _color = new(UnityEngine.Color.white);
        private readonly ReactiveProperty<bool> _isVisible = new(true);
        private readonly Subject<Unit> _onClicked = new();

        public IconButtonViewHubProperty()
        {
            _isEnabled.AddTo(_disposable);
            _sprite.AddTo(_disposable);
            _color.AddTo(_disposable);
            _isVisible.AddTo(_disposable);
            _onClicked.AddTo(_disposable);
        }

        ReactiveProperty<bool> IButtonViewHubProperty.IsEnabled => _isEnabled;
        Observable<Unit> IButtonViewHubProperty.OnClicked => _onClicked;
        void IButtonViewHubProperty.RequestClick() => _onClicked.OnNext(Unit.Default);
        ReactiveProperty<Sprite> IIconViewHubProperty.Sprite => _sprite;
        ReactiveProperty<Color> IIconViewHubProperty.Color => _color;
        ReactiveProperty<bool> IIconViewHubProperty.IsVisible => _isVisible;

        public void Dispose()
        {
            _disposable.Dispose();
        }
    }
}
