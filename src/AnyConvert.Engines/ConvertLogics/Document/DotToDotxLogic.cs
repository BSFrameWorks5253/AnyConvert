using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOT → DOTX.</summary>
public sealed class DotToDotxLogic : ConversionPairLogicBase
{
    public override string From => "dot";
    public override string To => "dotx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOT to DOTX";
}
