using R3;
using Covagame.LVH.Common;

namespace Covagame.AtomicDesign.UI2d
{
    public interface IButtonViewHubProperty : IHubProperty
    {
        ReactiveProperty<bool> IsEnabled { get; }
        Observable<Unit> OnClicked { get; }
        void RequestClick();
    }
}
