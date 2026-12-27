using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → XBM.</summary>
public sealed class WbmpToXbmLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to XBM";
}
