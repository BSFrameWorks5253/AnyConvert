using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → WEBP.</summary>
public sealed class HeicToWebpLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to WEBP";
}
