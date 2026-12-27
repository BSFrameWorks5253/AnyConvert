using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → PNG.</summary>
public sealed class FitsToPngLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to PNG";
}
