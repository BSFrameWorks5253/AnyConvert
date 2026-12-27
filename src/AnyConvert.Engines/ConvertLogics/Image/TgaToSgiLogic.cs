using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → SGI.</summary>
public sealed class TgaToSgiLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to SGI";
}
