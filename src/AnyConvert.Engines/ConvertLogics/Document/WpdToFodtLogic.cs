using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for WPD → FODT.</summary>
public sealed class WpdToFodtLogic : ConversionPairLogicBase
{
    public override string From => "wpd";
    public override string To => "fodt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "WPD to FODT";
}
