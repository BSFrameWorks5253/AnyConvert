using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for ClarisWorks → FODT.</summary>
public sealed class CwkToFodtLogic : ConversionPairLogicBase
{
    public override string From => "cwk";
    public override string To => "fodt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "ClarisWorks to FODT";
}
