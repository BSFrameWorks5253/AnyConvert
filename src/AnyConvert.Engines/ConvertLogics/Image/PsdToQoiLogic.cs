using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSD → QOI.</summary>
public sealed class PsdToQoiLogic : ConversionPairLogicBase
{
    public override string From => "psd";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSD to QOI";
}
