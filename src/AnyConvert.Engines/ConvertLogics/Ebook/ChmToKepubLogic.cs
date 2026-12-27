using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CHM → KEPUB.</summary>
public sealed class ChmToKepubLogic : ConversionPairLogicBase
{
    public override string From => "chm";
    public override string To => "kepub";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CHM to KEPUB";
}
