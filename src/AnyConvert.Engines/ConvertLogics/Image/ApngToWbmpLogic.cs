using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for APNG → WBMP.</summary>
public sealed class ApngToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "APNG to WBMP";
}
