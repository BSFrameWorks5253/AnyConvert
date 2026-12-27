using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4S → 3G2.</summary>
public sealed class M4sToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "m4s";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4S to 3G2";
}
