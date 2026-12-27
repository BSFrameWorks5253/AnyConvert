using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSD → APNG.</summary>
public sealed class PsdToApngLogic : ConversionPairLogicBase
{
    public override string From => "psd";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSD to APNG";
}
