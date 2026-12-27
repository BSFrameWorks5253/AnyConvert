using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → ICO.</summary>
public sealed class WbmpToIcoLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to ICO";
}
