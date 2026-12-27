using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPG → WBMP.</summary>
public sealed class JpgToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "jpg";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPG to WBMP";
}
