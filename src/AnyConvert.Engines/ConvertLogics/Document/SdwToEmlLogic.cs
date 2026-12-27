using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for SDW → EML.</summary>
public sealed class SdwToEmlLogic : ConversionPairLogicBase
{
    public override string From => "sdw";
    public override string To => "eml";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "SDW to EML";
}
