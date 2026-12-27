using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOCM → FODT.</summary>
public sealed class DocmToFodtLogic : ConversionPairLogicBase
{
    public override string From => "docm";
    public override string To => "fodt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOCM to FODT";
}
