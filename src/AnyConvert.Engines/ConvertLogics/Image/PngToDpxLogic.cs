using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PNG → DPX.</summary>
public sealed class PngToDpxLogic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PNG to DPX";
}
