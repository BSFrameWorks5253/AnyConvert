using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for ClarisWorks → EML.</summary>
public sealed class CwkToEmlLogic : ConversionPairLogicBase
{
    public override string From => "cwk";
    public override string To => "eml";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "ClarisWorks to EML";
}
