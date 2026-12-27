using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for OFD → EML.</summary>
public sealed class OfdToEmlLogic : ConversionPairLogicBase
{
    public override string From => "ofd";
    public override string To => "eml";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "OFD to EML";
}
