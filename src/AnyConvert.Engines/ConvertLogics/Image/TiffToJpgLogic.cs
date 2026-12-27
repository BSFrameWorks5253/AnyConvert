using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TIFF → JPG.</summary>
public sealed class TiffToJpgLogic : ConversionPairLogicBase
{
    public override string From => "tiff";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TIFF to JPG";
}
