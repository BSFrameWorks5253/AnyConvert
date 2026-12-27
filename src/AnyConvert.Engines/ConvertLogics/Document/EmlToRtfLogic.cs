using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for EML → RTF.</summary>
public sealed class EmlToRtfLogic : ConversionPairLogicBase
{
    public override string From => "eml";
    public override string To => "rtf";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "EML to RTF";
}
