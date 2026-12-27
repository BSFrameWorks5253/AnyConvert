using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → WEBP.</summary>
public sealed class PcdToWebpLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to WEBP";
}
