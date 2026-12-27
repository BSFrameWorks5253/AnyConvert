using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for XPS → DOTM.</summary>
public sealed class XpsToDotmLogic : ConversionPairLogicBase
{
    public override string From => "xps";
    public override string To => "dotm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "XPS to DOTM";
}
