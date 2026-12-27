using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOT → RTF.</summary>
public sealed class DotToRtfLogic : ConversionPairLogicBase
{
    public override string From => "dot";
    public override string To => "rtf";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOT to RTF";
}
