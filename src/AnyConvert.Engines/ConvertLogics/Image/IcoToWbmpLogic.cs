using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → WBMP.</summary>
public sealed class IcoToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to WBMP";
}
