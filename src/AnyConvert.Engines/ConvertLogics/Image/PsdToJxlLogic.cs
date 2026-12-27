using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSD → JPEG XL.</summary>
public sealed class PsdToJxlLogic : ConversionPairLogicBase
{
    public override string From => "psd";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSD to JPEG XL";
}
