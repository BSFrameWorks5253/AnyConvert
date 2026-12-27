using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → TIFF.</summary>
public sealed class WbmpToTiffLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to TIFF";
}
