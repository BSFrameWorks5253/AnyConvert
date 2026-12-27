using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → AVIF.</summary>
public sealed class PcdToAvifLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to AVIF";
}
