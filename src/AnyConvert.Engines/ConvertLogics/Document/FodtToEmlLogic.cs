using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for FODT → EML.</summary>
public sealed class FodtToEmlLogic : ConversionPairLogicBase
{
    public override string From => "fodt";
    public override string To => "eml";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "FODT to EML";
}
