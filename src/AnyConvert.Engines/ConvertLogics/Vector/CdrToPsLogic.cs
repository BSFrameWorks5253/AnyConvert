using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for CDR → PS.</summary>
public sealed class CdrToPsLogic : ConversionPairLogicBase
{
    public override string From => "cdr";
    public override string To => "ps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "CDR to PS";
}
