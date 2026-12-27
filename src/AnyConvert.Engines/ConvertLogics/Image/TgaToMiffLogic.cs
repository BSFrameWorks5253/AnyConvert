using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → MIFF.</summary>
public sealed class TgaToMiffLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to MIFF";
}
