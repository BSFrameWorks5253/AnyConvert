using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for MOBI → CBZ.</summary>
public sealed class MobiToCbzLogic : ConversionPairLogicBase
{
    public override string From => "mobi";
    public override string To => "cbz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "MOBI to CBZ";
}
