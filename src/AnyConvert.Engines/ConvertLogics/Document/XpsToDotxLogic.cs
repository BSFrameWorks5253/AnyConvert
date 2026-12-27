using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for XPS → DOTX.</summary>
public sealed class XpsToDotxLogic : ConversionPairLogicBase
{
    public override string From => "xps";
    public override string To => "dotx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "XPS to DOTX";
}
