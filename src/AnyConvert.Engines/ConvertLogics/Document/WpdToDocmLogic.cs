using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for WPD → DOCM.</summary>
public sealed class WpdToDocmLogic : ConversionPairLogicBase
{
    public override string From => "wpd";
    public override string To => "docm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "WPD to DOCM";
}
