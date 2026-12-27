using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSD → XPM.</summary>
public sealed class PsdToXpmLogic : ConversionPairLogicBase
{
    public override string From => "psd";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSD to XPM";
}
