using R3;
using UnityEngine;
using Covagame.LVH.Common;

namespace Covagame.AtomicDesign.UI2d
{
    public interface IIconViewHubProperty : IHubProperty
    {
        ReactiveProperty<Sprite> Sprite { get; }
        ReactiveProperty<Color> Color { get; }
        ReactiveProperty<bool> IsVisible { get; }
    }
}
