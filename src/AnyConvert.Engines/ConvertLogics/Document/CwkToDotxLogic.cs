using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for ClarisWorks → DOTX.</summary>
public sealed class CwkToDotxLogic : ConversionPairLogicBase
{
    public override string From => "cwk";
    public override string To => "dotx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "ClarisWorks to DOTX";
}
