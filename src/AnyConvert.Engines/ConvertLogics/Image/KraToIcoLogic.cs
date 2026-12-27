using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Krita (KRA) → ICO.</summary>
public sealed class KraToIcoLogic : ConversionPairLogicBase
{
    public override string From => "kra";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Krita (KRA) to ICO";
}
