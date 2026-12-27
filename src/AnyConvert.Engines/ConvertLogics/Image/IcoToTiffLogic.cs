using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → TIFF.</summary>
public sealed class IcoToTiffLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to TIFF";
}
