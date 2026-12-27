using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for SDW → FODT.</summary>
public sealed class SdwToFodtLogic : ConversionPairLogicBase
{
    public override string From => "sdw";
    public override string To => "fodt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "SDW to FODT";
}
