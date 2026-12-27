using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → CUR.</summary>
public sealed class TgaToCurLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to CUR";
}
