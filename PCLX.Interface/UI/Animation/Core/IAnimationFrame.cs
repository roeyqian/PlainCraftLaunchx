using System;
using System.Windows;
using PCLX.Interface.UI.Animation.Animatable;

namespace PCLX.Interface.UI.Animation.Core;

public interface IAnimationFrame
{
    Action GetAction();
}