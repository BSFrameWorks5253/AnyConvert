using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for MOBI → KEPUB.</summary>
public sealed class MobiToKepubLogic : ConversionPairLogicBase
{
    public override string From => "mobi";
    public override string To => "kepub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "MOBI to KEPUB";
}
