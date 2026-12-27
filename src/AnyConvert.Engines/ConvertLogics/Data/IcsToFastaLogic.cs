using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for iCalendar → FASTA.</summary>
public sealed class IcsToFastaLogic : ConversionPairLogicBase
{
    public override string From => "ics";
    public override string To => "fasta";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "iCalendar to FASTA";
}
