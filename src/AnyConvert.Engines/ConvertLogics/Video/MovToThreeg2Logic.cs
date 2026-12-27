using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → 3G2.</summary>
public sealed class MovToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to 3G2";
}
