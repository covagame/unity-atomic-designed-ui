using R3;
using Covagame.LVH.Common;

namespace Covagame.AtomicDesign.UI2d
{
    public interface ILabelViewHubProperty : IHubProperty
    {
        ReactiveProperty<string> Text { get; }
    }
}
