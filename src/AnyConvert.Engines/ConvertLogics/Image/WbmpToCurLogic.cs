using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → CUR.</summary>
public sealed class WbmpToCurLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to CUR";
}
