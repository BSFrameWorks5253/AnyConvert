using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → MIFF.</summary>
public sealed class WbmpToMiffLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to MIFF";
}
