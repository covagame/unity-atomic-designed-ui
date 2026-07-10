using R3;

namespace Covagame.AtomicDesign.UI2d
{
    public sealed class LabelViewHubProperty : ILabelViewHubProperty
    {
        private readonly CompositeDisposable _disposable = new();
        private readonly ReactiveProperty<string> _text = new(string.Empty);

        public LabelViewHubProperty()
        {
            _text.AddTo(_disposable);
        }

        ReactiveProperty<string> ILabelViewHubProperty.Text => _text;

        public void Dispose()
        {
            _disposable.Dispose();
        }
    }
}
