using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → DPX.</summary>
public sealed class WbmpToDpxLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to DPX";
}
