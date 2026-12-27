using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → PNG.</summary>
public sealed class WbmpToPngLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to PNG";
}
