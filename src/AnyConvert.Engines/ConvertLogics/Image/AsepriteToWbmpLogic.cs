using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → WBMP.</summary>
public sealed class AsepriteToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to WBMP";
}
