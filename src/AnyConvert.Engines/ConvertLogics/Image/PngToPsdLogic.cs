using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PNG → PSD.</summary>
public sealed class PngToPsdLogic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PNG to PSD";
}
