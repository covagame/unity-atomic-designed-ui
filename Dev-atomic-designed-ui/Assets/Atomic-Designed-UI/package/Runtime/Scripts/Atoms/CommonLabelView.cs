using Covagame.LVH.Common;
using R3;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UI;

namespace Covagame.AtomicDesign.UI2d
{
    public sealed class CommonLabelView : MonoBehaviour, IView<ILabelViewHubProperty>
    {
        [SerializeField] private Text _label;
        private CompositeDisposable _bindingDisposable = new();

        public void Dispose()
        {
            _bindingDisposable.Dispose();
        }

        private void Reset()
        {
            TryGetComponent(out _label);
        }

        private void Awake()
        {
            if (_label == null)
            {
                TryGetComponent(out _label);
            }

            Assert.IsNotNull(_label, "[CommonLabelView] _label is null.");
        }

        private void OnDestroy()
        {
            Dispose();
        }

        void IView<ILabelViewHubProperty>.Bind(ILabelViewHubProperty property)
        {
            _bindingDisposable.Dispose();
            _bindingDisposable = new CompositeDisposable();

            property.Text
                .Subscribe(text => _label.text = text)
                .AddTo(_bindingDisposable);
        }
    }
}
