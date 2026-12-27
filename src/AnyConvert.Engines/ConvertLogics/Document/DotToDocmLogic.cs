using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOT → DOCM.</summary>
public sealed class DotToDocmLogic : ConversionPairLogicBase
{
    public override string From => "dot";
    public override string To => "docm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOT to DOCM";
}
