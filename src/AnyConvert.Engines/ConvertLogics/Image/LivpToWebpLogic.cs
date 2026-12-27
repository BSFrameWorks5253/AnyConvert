using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Live Photo (LIVP) → WEBP.</summary>
public sealed class LivpToWebpLogic : ConversionPairLogicBase
{
    public override string From => "livp";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Live Photo (LIVP) to WEBP";
}
