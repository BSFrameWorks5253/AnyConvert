using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Krita (KRA) → SGI.</summary>
public sealed class KraToSgiLogic : ConversionPairLogicBase
{
    public override string From => "kra";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Krita (KRA) to SGI";
}
