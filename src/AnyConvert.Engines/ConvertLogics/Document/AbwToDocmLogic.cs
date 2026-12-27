using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for ABW → DOCM.</summary>
public sealed class AbwToDocmLogic : ConversionPairLogicBase
{
    public override string From => "abw";
    public override string To => "docm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "ABW to DOCM";
}
