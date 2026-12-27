using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Live Photo (LIVP) → ICO.</summary>
public sealed class LivpToIcoLogic : ConversionPairLogicBase
{
    public override string From => "livp";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Live Photo (LIVP) to ICO";
}
