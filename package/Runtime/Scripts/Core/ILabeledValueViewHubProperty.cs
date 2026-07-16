using Covagame.LVH.Common;
using R3;

namespace Covagame.AtomicDesign.UI2d
{
    public interface ILabeledValueViewHubProperty : IHubProperty
    {
        ReadOnlyReactiveProperty<string> Label { get; }
        ReadOnlyReactiveProperty<string> Value { get; }
        void SetValue(string value);
    }
}
