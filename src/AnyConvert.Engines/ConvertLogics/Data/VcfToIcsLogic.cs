using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for vCard → iCalendar.</summary>
public sealed class VcfToIcsLogic : ConversionPairLogicBase
{
    public override string From => "vcf";
    public override string To => "ics";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "vCard to iCalendar";
}
