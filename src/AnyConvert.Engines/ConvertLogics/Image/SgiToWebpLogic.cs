using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SGI → WEBP.</summary>
public sealed class SgiToWebpLogic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SGI to WEBP";
}
