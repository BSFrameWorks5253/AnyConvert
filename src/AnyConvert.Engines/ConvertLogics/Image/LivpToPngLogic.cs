using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Live Photo (LIVP) → PNG.</summary>
public sealed class LivpToPngLogic : ConversionPairLogicBase
{
    public override string From => "livp";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Live Photo (LIVP) to PNG";
}
