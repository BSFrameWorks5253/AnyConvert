using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Live Photo (LIVP) → ICNS.</summary>
public sealed class LivpToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "livp";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Live Photo (LIVP) to ICNS";
}
