using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → ICO.</summary>
public sealed class TgaToIcoLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to ICO";
}
