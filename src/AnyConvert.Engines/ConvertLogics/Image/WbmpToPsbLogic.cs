using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → PSB.</summary>
public sealed class WbmpToPsbLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to PSB";
}
