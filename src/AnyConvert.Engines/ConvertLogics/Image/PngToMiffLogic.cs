using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PNG → MIFF.</summary>
public sealed class PngToMiffLogic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PNG to MIFF";
}
