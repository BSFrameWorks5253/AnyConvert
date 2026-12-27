using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TIFF → HEIC.</summary>
public sealed class TiffToHeicLogic : ConversionPairLogicBase
{
    public override string From => "tiff";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TIFF to HEIC";
}
