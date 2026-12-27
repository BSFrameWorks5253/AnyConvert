using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for CDR → WMF.</summary>
public sealed class CdrToWmfLogic : ConversionPairLogicBase
{
    public override string From => "cdr";
    public override string To => "wmf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "CDR to WMF";
}
