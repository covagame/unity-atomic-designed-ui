using R3;
using Covagame.LVH.Common;

namespace Covagame.AtomicDesign.UI2d
{
    public interface IToggleViewHubProperty : IHubProperty
    {
        ReactiveProperty<bool> IsOn { get; }
        ReactiveProperty<bool> IsEnabled { get; }
        Observable<bool> OnValueChanged { get; }
        void RequestSetIsOn(bool isOn);
    }
}
