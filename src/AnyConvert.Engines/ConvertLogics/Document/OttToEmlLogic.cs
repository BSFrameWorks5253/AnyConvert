using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for OTT → EML.</summary>
public sealed class OttToEmlLogic : ConversionPairLogicBase
{
    public override string From => "ott";
    public override string To => "eml";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "OTT to EML";
}
