using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for ClarisWorks → ODT.</summary>
public sealed class CwkToOdtLogic : ConversionPairLogicBase
{
    public override string From => "cwk";
    public override string To => "odt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "ClarisWorks to ODT";
}
