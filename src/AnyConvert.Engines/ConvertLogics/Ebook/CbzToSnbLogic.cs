using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBZ → SNB.</summary>
public sealed class CbzToSnbLogic : ConversionPairLogicBase
{
    public override string From => "cbz";
    public override string To => "snb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBZ to SNB";
}
