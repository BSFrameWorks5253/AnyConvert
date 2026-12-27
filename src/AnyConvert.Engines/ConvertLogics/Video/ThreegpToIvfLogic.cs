using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → IVF.</summary>
public sealed class ThreegpToIvfLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "ivf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to IVF";
}
