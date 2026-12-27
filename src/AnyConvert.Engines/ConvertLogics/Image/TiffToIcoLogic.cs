using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TIFF → ICO.</summary>
public sealed class TiffToIcoLogic : ConversionPairLogicBase
{
    public override string From => "tiff";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TIFF to ICO";
}
