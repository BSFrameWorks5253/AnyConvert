using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → WBMP.</summary>
public sealed class HeicToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to WBMP";
}
