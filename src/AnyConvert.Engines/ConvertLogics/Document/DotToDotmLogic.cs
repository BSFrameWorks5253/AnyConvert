using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOT → DOTM.</summary>
public sealed class DotToDotmLogic : ConversionPairLogicBase
{
    public override string From => "dot";
    public override string To => "dotm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOT to DOTM";
}
