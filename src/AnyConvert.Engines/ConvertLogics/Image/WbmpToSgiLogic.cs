using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → SGI.</summary>
public sealed class WbmpToSgiLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to SGI";
}
