using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPG → TIFF.</summary>
public sealed class JpgToTiffLogic : ConversionPairLogicBase
{
    public override string From => "jpg";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPG to TIFF";
}
