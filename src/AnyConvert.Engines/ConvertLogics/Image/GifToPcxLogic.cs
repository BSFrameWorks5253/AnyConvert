using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → PCX.</summary>
public sealed class GifToPcxLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to PCX";
}
