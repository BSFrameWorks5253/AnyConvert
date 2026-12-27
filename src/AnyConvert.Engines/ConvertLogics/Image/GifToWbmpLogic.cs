using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → WBMP.</summary>
public sealed class GifToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to WBMP";
}
