using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Krita (KRA) → WBMP.</summary>
public sealed class KraToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "kra";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Krita (KRA) to WBMP";
}
