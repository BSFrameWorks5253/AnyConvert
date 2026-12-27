using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for RTF → EML.</summary>
public sealed class RtfToEmlLogic : ConversionPairLogicBase
{
    public override string From => "rtf";
    public override string To => "eml";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "RTF to EML";
}
