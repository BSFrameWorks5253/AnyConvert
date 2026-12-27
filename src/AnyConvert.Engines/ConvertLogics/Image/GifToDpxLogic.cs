using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → DPX.</summary>
public sealed class GifToDpxLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to DPX";
}
