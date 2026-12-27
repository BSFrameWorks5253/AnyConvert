using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → TIFF.</summary>
public sealed class PcdToTiffLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to TIFF";
}
