using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for ClarisWorks → DOC.</summary>
public sealed class CwkToDocLogic : ConversionPairLogicBase
{
    public override string From => "cwk";
    public override string To => "doc";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "ClarisWorks to DOC";
}
