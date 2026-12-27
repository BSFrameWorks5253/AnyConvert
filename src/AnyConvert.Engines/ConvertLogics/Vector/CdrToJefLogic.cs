using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for CDR → JEF.</summary>
public sealed class CdrToJefLogic : ConversionPairLogicBase
{
    public override string From => "cdr";
    public override string To => "jef";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "CDR to JEF";
}
