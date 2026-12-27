using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PNG → CUR.</summary>
public sealed class PngToCurLogic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PNG to CUR";
}
