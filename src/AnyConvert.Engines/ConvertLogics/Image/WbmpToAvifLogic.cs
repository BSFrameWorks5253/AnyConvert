using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → AVIF.</summary>
public sealed class WbmpToAvifLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to AVIF";
}
