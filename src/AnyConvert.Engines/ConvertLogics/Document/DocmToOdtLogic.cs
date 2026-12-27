using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOCM → ODT.</summary>
public sealed class DocmToOdtLogic : ConversionPairLogicBase
{
    public override string From => "docm";
    public override string To => "odt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOCM to ODT";
}
