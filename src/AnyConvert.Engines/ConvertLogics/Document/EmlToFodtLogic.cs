using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for EML → FODT.</summary>
public sealed class EmlToFodtLogic : ConversionPairLogicBase
{
    public override string From => "eml";
    public override string To => "fodt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "EML to FODT";
}
