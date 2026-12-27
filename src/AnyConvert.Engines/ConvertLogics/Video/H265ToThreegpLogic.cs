using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.265 → 3GP.</summary>
public sealed class H265ToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "h265";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.265 to 3GP";
}
