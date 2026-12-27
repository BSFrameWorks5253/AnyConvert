using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Live Photo (LIVP) → WBMP.</summary>
public sealed class LivpToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "livp";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Live Photo (LIVP) to WBMP";
}
