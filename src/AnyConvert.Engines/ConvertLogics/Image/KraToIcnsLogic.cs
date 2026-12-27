using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Krita (KRA) → ICNS.</summary>
public sealed class KraToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "kra";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Krita (KRA) to ICNS";
}
