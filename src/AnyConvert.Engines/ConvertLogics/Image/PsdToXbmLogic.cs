using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSD → XBM.</summary>
public sealed class PsdToXbmLogic : ConversionPairLogicBase
{
    public override string From => "psd";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSD to XBM";
}
