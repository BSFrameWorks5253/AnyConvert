using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TIFF → DDS.</summary>
public sealed class TiffToDdsLogic : ConversionPairLogicBase
{
    public override string From => "tiff";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TIFF to DDS";
}
