using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → PSD.</summary>
public sealed class GifToPsdLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to PSD";
}
