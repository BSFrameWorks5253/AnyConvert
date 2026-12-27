using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Krita (KRA) → MIFF.</summary>
public sealed class KraToMiffLogic : ConversionPairLogicBase
{
    public override string From => "kra";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Krita (KRA) to MIFF";
}
