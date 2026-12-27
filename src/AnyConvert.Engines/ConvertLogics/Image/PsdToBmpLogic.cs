using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSD → BMP.</summary>
public sealed class PsdToBmpLogic : ConversionPairLogicBase
{
    public override string From => "psd";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSD to BMP";
}
