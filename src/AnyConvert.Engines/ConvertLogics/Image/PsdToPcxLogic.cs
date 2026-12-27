using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSD → PCX.</summary>
public sealed class PsdToPcxLogic : ConversionPairLogicBase
{
    public override string From => "psd";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSD to PCX";
}
