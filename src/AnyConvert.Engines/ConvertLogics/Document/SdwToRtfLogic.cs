using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for SDW → RTF.</summary>
public sealed class SdwToRtfLogic : ConversionPairLogicBase
{
    public override string From => "sdw";
    public override string To => "rtf";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "SDW to RTF";
}
