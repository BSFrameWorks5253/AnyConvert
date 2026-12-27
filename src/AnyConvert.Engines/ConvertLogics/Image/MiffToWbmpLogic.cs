using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MIFF → WBMP.</summary>
public sealed class MiffToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "miff";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MIFF to WBMP";
}
