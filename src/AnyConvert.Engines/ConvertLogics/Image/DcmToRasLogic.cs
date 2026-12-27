using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DICOM → Sun Raster.</summary>
public sealed class DcmToRasLogic : ConversionPairLogicBase
{
    public override string From => "dcm";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DICOM to Sun Raster";
}
