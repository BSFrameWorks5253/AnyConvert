using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSD → TIFF.</summary>
public sealed class PsdToTiffLogic : ConversionPairLogicBase
{
    public override string From => "psd";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSD to TIFF";
}
