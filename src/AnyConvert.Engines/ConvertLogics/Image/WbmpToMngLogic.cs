using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → MNG.</summary>
public sealed class WbmpToMngLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to MNG";
}
