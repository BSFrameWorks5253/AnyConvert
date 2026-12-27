using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Krita (KRA) → HEIC.</summary>
public sealed class KraToHeicLogic : ConversionPairLogicBase
{
    public override string From => "kra";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Krita (KRA) to HEIC";
}
