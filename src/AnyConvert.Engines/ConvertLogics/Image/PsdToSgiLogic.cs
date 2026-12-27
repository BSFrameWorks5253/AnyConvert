using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSD → SGI.</summary>
public sealed class PsdToSgiLogic : ConversionPairLogicBase
{
    public override string From => "psd";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSD to SGI";
}
