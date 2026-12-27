using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CHM → CBZ.</summary>
public sealed class ChmToCbzLogic : ConversionPairLogicBase
{
    public override string From => "chm";
    public override string To => "cbz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CHM to CBZ";
}
