using System.Windows.Media;
using PCLX.Interface.UI.Animation.Animatable;
using PCLX.Interface.UI.Animation.Core;
using PCLX.Interface.UI.Animation.ValueProcessor;

namespace PCLX.Interface.UI.Animation;

public class MatrixFromToAnimation : FromToAnimationBase<Matrix>
{
    public override IAnimationFrame? ComputeNextFrame(IAnimatable target)
    {
        // 应用缓动函数
        var easedProgress = Easing.Ease(CurrentFrame, TotalFrames);

        // 计算当前值
        CurrentValue = ValueType == AnimationValueType.Relative
            ? ValueProcessorManager.Add(From, ValueProcessorManager.Scale(To, easedProgress))
            : ValueProcessorManager.Add(From,
                ValueProcessorManager.Scale(ValueProcessorManager.Subtract(To, From), easedProgress));

        return base.ComputeNextFrame(target);
    }
}