using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → PFM.</summary>
public sealed class WbmpToPfmLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to PFM";
}
