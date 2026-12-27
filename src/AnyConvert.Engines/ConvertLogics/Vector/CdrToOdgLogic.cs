using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for CDR → ODG.</summary>
public sealed class CdrToOdgLogic : ConversionPairLogicBase
{
    public override string From => "cdr";
    public override string To => "odg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "CDR to ODG";
}
