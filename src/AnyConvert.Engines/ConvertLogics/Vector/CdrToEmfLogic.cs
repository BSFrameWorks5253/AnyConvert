using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for CDR → EMF.</summary>
public sealed class CdrToEmfLogic : ConversionPairLogicBase
{
    public override string From => "cdr";
    public override string To => "emf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "CDR to EMF";
}
