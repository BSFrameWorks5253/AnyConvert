using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for ClarisWorks → RTF.</summary>
public sealed class CwkToRtfLogic : ConversionPairLogicBase
{
    public override string From => "cwk";
    public override string To => "rtf";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "ClarisWorks to RTF";
}
