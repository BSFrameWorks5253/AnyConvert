using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → AVIF.</summary>
public sealed class HeicToAvifLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to AVIF";
}
