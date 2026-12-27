using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → APNG.</summary>
public sealed class WbmpToApngLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to APNG";
}
