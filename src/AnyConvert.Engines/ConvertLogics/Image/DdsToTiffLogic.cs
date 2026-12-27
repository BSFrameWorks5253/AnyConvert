using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → TIFF.</summary>
public sealed class DdsToTiffLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to TIFF";
}
