using Covagame.LVH.Common;
using R3;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UI;

namespace Covagame.AtomicDesign.UI2d
{
    public sealed class CommonIconView : MonoBehaviour, IView<IIconViewHubProperty>
    {
        [SerializeField] private Image _icon;
        private CompositeDisposable _bindingDisposable = new();

        public void Dispose()
        {
            _bindingDisposable.Dispose();
        }

        private void Reset()
        {
            TryGetComponent(out _icon);
        }

        private void Awake()
        {
            if (_icon == null)
            {
                TryGetComponent(out _icon);
            }

            Assert.IsNotNull(_icon, "[CommonIconView] _icon is null.");
        }

        private void OnDestroy()
        {
            Dispose();
        }

        void IView<IIconViewHubProperty>.Bind(IIconViewHubProperty property)
        {
            _bindingDisposable.Dispose();
            _bindingDisposable = new CompositeDisposable();

            property.Sprite
                .Subscribe(sprite => _icon.sprite = sprite)
                .AddTo(_bindingDisposable);
            property.Color
                .Subscribe(color => _icon.color = color)
                .AddTo(_bindingDisposable);
            property.IsVisible
                .Subscribe(isVisible => _icon.enabled = isVisible)
                .AddTo(_bindingDisposable);
        }
    }
}
