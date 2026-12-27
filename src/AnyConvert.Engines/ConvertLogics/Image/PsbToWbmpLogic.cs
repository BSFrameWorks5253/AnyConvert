using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSB → WBMP.</summary>
public sealed class PsbToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSB to WBMP";
}
