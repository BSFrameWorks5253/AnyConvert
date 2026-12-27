using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PNG → HEIC.</summary>
public sealed class PngToHeicLogic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PNG to HEIC";
}
