using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for ClarisWorks → DOCM.</summary>
public sealed class CwkToDocmLogic : ConversionPairLogicBase
{
    public override string From => "cwk";
    public override string To => "docm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "ClarisWorks to DOCM";
}
