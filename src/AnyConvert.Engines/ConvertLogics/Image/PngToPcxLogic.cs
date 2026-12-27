using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PNG → PCX.</summary>
public sealed class PngToPcxLogic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PNG to PCX";
}
