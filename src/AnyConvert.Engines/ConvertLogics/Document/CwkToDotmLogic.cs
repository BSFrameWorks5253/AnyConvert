using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for ClarisWorks → DOTM.</summary>
public sealed class CwkToDotmLogic : ConversionPairLogicBase
{
    public override string From => "cwk";
    public override string To => "dotm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "ClarisWorks to DOTM";
}
