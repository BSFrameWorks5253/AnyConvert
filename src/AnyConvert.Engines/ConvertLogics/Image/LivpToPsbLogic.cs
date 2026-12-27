using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Live Photo (LIVP) → PSB.</summary>
public sealed class LivpToPsbLogic : ConversionPairLogicBase
{
    public override string From => "livp";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Live Photo (LIVP) to PSB";
}
