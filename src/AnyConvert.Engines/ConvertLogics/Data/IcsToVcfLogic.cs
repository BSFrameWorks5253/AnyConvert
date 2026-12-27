using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for iCalendar → vCard.</summary>
public sealed class IcsToVcfLogic : ConversionPairLogicBase
{
    public override string From => "ics";
    public override string To => "vcf";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "iCalendar to vCard";
}
