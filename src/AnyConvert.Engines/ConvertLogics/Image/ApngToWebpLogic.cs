using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for APNG → WEBP.</summary>
public sealed class ApngToWebpLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "APNG to WEBP";
}
