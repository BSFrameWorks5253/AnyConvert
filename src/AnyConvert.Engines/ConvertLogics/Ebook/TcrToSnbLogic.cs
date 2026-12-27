using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for TCR → SNB.</summary>
public sealed class TcrToSnbLogic : ConversionPairLogicBase
{
    public override string From => "tcr";
    public override string To => "snb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "TCR to SNB";
}
