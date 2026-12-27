using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSD → ICNS.</summary>
public sealed class PsdToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "psd";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSD to ICNS";
}
