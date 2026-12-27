using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Live Photo (LIVP) → AVIF.</summary>
public sealed class LivpToAvifLogic : ConversionPairLogicBase
{
    public override string From => "livp";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Live Photo (LIVP) to AVIF";
}
