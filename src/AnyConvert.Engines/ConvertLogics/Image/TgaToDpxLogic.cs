using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → DPX.</summary>
public sealed class TgaToDpxLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to DPX";
}
