using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for FASTA → iCalendar.</summary>
public sealed class FastaToIcsLogic : ConversionPairLogicBase
{
    public override string From => "fasta";
    public override string To => "ics";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "FASTA to iCalendar";
}
