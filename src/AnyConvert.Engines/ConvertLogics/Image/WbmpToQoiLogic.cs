using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → QOI.</summary>
public sealed class WbmpToQoiLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to QOI";
}
