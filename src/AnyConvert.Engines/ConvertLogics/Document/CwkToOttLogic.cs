using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for ClarisWorks → OTT.</summary>
public sealed class CwkToOttLogic : ConversionPairLogicBase
{
    public override string From => "cwk";
    public override string To => "ott";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "ClarisWorks to OTT";
}
