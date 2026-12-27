using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Live Photo (LIVP) → PSD.</summary>
public sealed class LivpToPsdLogic : ConversionPairLogicBase
{
    public override string From => "livp";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Live Photo (LIVP) to PSD";
}
