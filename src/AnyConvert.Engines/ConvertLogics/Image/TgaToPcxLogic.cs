using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → PCX.</summary>
public sealed class TgaToPcxLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to PCX";
}
