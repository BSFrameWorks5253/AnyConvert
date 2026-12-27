using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → 3G2.</summary>
public sealed class ModToThreeg2Logic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "3g2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to 3G2";
}
