using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → BMP.</summary>
public sealed class WbmpToBmpLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to BMP";
}
