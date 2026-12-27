using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → WEBP.</summary>
public sealed class IcoToWebpLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to WEBP";
}
