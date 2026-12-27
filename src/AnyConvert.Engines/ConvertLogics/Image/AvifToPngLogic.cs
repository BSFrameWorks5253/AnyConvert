using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → PNG.</summary>
public sealed class AvifToPngLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to PNG";
}
