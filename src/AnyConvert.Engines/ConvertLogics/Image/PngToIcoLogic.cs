using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PNG → ICO.</summary>
public sealed class PngToIcoLogic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PNG to ICO";
}
