using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Blizzard Texture (BLP) → WBMP.</summary>
public sealed class BlpToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "blp";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Blizzard Texture (BLP) to WBMP";
}
