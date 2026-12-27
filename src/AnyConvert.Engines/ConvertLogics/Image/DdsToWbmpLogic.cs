using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → WBMP.</summary>
public sealed class DdsToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to WBMP";
}
