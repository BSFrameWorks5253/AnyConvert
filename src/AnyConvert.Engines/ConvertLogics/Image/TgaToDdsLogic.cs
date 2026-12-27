using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → DDS.</summary>
public sealed class TgaToDdsLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to DDS";
}
