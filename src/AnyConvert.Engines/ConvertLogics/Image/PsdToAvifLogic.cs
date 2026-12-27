using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSD → AVIF.</summary>
public sealed class PsdToAvifLogic : ConversionPairLogicBase
{
    public override string From => "psd";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSD to AVIF";
}
