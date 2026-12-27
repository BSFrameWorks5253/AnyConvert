using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for WPS → FODT.</summary>
public sealed class WpsToFodtLogic : ConversionPairLogicBase
{
    public override string From => "wps";
    public override string To => "fodt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "WPS to FODT";
}
