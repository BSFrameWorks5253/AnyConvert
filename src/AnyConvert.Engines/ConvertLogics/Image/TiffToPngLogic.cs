using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TIFF → PNG.</summary>
public sealed class TiffToPngLogic : ConversionPairLogicBase
{
    public override string From => "tiff";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TIFF to PNG";
}
