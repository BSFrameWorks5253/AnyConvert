using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for SnapGene DNA → iCalendar.</summary>
public sealed class DnaToIcsLogic : ConversionPairLogicBase
{
    public override string From => "dna";
    public override string To => "ics";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "SnapGene DNA to iCalendar";
}
