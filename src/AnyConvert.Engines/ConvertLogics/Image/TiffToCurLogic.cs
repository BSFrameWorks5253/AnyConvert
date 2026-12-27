using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TIFF → CUR.</summary>
public sealed class TiffToCurLogic : ConversionPairLogicBase
{
    public override string From => "tiff";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TIFF to CUR";
}
