using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for CDR → PES.</summary>
public sealed class CdrToPesLogic : ConversionPairLogicBase
{
    public override string From => "cdr";
    public override string To => "pes";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "CDR to PES";
}
