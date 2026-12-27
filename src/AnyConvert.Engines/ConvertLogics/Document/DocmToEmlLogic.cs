using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOCM → EML.</summary>
public sealed class DocmToEmlLogic : ConversionPairLogicBase
{
    public override string From => "docm";
    public override string To => "eml";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOCM to EML";
}
