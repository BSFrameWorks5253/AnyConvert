using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBR → SNB.</summary>
public sealed class CbrToSnbLogic : ConversionPairLogicBase
{
    public override string From => "cbr";
    public override string To => "snb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBR to SNB";
}
