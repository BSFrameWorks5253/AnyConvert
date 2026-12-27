using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOC → RTF.</summary>
public sealed class DocToRtfLogic : ConversionPairLogicBase
{
    public override string From => "doc";
    public override string To => "rtf";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOC to RTF";
}
