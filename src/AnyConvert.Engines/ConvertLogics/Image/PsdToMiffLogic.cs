using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSD → MIFF.</summary>
public sealed class PsdToMiffLogic : ConversionPairLogicBase
{
    public override string From => "psd";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSD to MIFF";
}
