using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for CDR → DST.</summary>
public sealed class CdrToDstLogic : ConversionPairLogicBase
{
    public override string From => "cdr";
    public override string To => "dst";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "CDR to DST";
}
