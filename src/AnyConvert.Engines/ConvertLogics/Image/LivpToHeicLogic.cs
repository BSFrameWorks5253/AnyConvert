using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Live Photo (LIVP) → HEIC.</summary>
public sealed class LivpToHeicLogic : ConversionPairLogicBase
{
    public override string From => "livp";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Live Photo (LIVP) to HEIC";
}
