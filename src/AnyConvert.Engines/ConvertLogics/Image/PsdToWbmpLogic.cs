using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSD → WBMP.</summary>
public sealed class PsdToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "psd";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSD to WBMP";
}
