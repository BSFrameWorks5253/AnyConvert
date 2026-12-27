using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → AVIF.</summary>
public sealed class IcoToAvifLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to AVIF";
}
