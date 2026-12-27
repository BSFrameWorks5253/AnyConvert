using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for ABW → FODT.</summary>
public sealed class AbwToFodtLogic : ConversionPairLogicBase
{
    public override string From => "abw";
    public override string To => "fodt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "ABW to FODT";
}
