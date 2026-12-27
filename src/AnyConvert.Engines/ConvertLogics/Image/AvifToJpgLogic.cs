using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → JPG.</summary>
public sealed class AvifToJpgLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to JPG";
}
