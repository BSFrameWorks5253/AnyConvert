using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Live Photo (LIVP) → MIFF.</summary>
public sealed class LivpToMiffLogic : ConversionPairLogicBase
{
    public override string From => "livp";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Live Photo (LIVP) to MIFF";
}
