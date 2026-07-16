using Covagame.LVH.Common;
using R3;
using TMPro;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UI;

namespace Covagame.AtomicDesign.UI2d
{
    public sealed class CommonLabelView : MonoBehaviour, IView<ILabelViewHubProperty>
    {
        [SerializeField] private Text _label;
        [SerializeField] private TMP_Text _textMeshProLabel;
        private CompositeDisposable _bindingDisposable = new();

        public void Dispose()
        {
            _bindingDisposable.Dispose();
        }

        private void Reset()
        {
            ResolveLabel();
            EnsureTextMeshProFont();
        }

        private void OnValidate()
        {
            ResolveLabel();
            EnsureTextMeshProFont();
        }

        private void Awake()
        {
            ResolveLabel();
            EnsureTextMeshProFont();
            Assert.IsTrue(_label != null || _textMeshProLabel != null,
                $"[{nameof(CommonLabelView)}] Neither Text nor TMP_Text is assigned.");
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
                .Subscribe(SetText)
                .AddTo(_bindingDisposable);
        }

        private void ResolveLabel()
        {
            if (_label == null && _textMeshProLabel == null)
            {
                TryGetComponent(out _label);
                TryGetComponent(out _textMeshProLabel);
            }
        }

        internal void SetText(string text)
        {
            if (_label != null)
            {
                _label.text = text;
            }

            if (_textMeshProLabel != null)
            {
                _textMeshProLabel.text = text;
            }
        }

        private void EnsureTextMeshProFont()
        {
            if (_textMeshProLabel != null && _textMeshProLabel.font == null && TMP_Settings.defaultFontAsset != null)
            {
                _textMeshProLabel.font = TMP_Settings.defaultFontAsset;
            }
        }
    }
}
