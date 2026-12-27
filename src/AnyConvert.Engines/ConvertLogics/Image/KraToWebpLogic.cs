using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Krita (KRA) → WEBP.</summary>
public sealed class KraToWebpLogic : ConversionPairLogicBase
{
    public override string From => "kra";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Krita (KRA) to WEBP";
}
