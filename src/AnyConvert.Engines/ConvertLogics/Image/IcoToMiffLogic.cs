using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → MIFF.</summary>
public sealed class IcoToMiffLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to MIFF";
}
