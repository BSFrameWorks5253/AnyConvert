using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Krita (KRA) → APNG.</summary>
public sealed class KraToApngLogic : ConversionPairLogicBase
{
    public override string From => "kra";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Krita (KRA) to APNG";
}
