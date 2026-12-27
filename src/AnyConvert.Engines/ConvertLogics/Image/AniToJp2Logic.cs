using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Animated cursor (ANI) → JPEG 2000.</summary>
public sealed class AniToJp2Logic : ConversionPairLogicBase
{
    public override string From => "ani";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Animated cursor (ANI) to JPEG 2000";
}
