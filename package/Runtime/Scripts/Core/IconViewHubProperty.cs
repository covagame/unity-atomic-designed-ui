using R3;
using UnityEngine;

namespace Covagame.AtomicDesign.UI2d
{
    public sealed class IconViewHubProperty : IIconViewHubProperty
    {
        private readonly CompositeDisposable _disposable = new();
        private readonly ReactiveProperty<Sprite> _sprite = new ReactiveProperty<Sprite>(null);
        private readonly ReactiveProperty<Color> _color = new(UnityEngine.Color.white);
        private readonly ReactiveProperty<bool> _isVisible = new(true);

        public IconViewHubProperty()
        {
            _sprite.AddTo(_disposable);
            _color.AddTo(_disposable);
            _isVisible.AddTo(_disposable);
        }

        ReactiveProperty<Sprite> IIconViewHubProperty.Sprite => _sprite;
        ReactiveProperty<Color> IIconViewHubProperty.Color => _color;
        ReactiveProperty<bool> IIconViewHubProperty.IsVisible => _isVisible;

        public void Dispose()
        {
            _disposable.Dispose();
        }
    }
}
