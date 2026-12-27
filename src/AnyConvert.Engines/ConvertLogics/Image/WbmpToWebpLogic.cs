using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → WEBP.</summary>
public sealed class WbmpToWebpLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to WEBP";
}
