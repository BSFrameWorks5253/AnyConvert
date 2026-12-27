using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → WBMP.</summary>
public sealed class PcdToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to WBMP";
}
