using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → TIFF.</summary>
public sealed class HeicToTiffLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to TIFF";
}
