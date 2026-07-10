using System;
using Covagame.LVH.Common;
using R3;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UI;

namespace Covagame.AtomicDesign.UI2d
{
    public sealed class IconButtonView : MonoBehaviour, IView<IIconButtonViewHubProperty>
    {
        [SerializeField] private CommonButtonView _buttonView;
        [SerializeField] private CommonIconView _iconView;
        private CompositeDisposable _bindingDisposable = new();
        private IIconButtonViewHubProperty _property;

        public void Dispose()
        {
            _bindingDisposable.Dispose();
        }

        private void Awake()
        {
            Assert.IsNotNull(_buttonView, "[IconButtonView] _buttonView is null.");
            Assert.IsNotNull(_iconView, "[IconButtonView] _iconView is null.");
        }

        private void OnDestroy()
        {
            Dispose();
        }

        private void Reset()
        {
            TryGetComponent(out _buttonView);
            TryGetComponent(out _iconView);
        }

        void IView<IIconButtonViewHubProperty>.Bind(IIconButtonViewHubProperty property)
        {
            (_buttonView as IView<IButtonViewHubProperty>)?.Bind(property);
            _buttonView?.AddTo(_bindingDisposable);
            (_iconView as IView<IIconViewHubProperty>)?.Bind(property);
            _iconView?.AddTo(_bindingDisposable);
        }

    }
}
