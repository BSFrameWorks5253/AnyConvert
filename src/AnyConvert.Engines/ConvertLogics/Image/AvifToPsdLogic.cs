using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → PSD.</summary>
public sealed class AvifToPsdLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to PSD";
}
