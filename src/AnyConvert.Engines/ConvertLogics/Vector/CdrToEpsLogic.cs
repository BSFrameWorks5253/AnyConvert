using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for CDR → EPS.</summary>
public sealed class CdrToEpsLogic : ConversionPairLogicBase
{
    public override string From => "cdr";
    public override string To => "eps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "CDR to EPS";
}
