using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TIFF → DPX.</summary>
public sealed class TiffToDpxLogic : ConversionPairLogicBase
{
    public override string From => "tiff";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TIFF to DPX";
}
