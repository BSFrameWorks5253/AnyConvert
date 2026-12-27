using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → PSD.</summary>
public sealed class TgaToPsdLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to PSD";
}
