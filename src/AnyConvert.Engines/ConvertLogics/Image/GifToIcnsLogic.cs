using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → ICNS.</summary>
public sealed class GifToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to ICNS";
}
