using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOT → EML.</summary>
public sealed class DotToEmlLogic : ConversionPairLogicBase
{
    public override string From => "dot";
    public override string To => "eml";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOT to EML";
}
