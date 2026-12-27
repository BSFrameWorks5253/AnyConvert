using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for FODT → RTF.</summary>
public sealed class FodtToRtfLogic : ConversionPairLogicBase
{
    public override string From => "fodt";
    public override string To => "rtf";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "FODT to RTF";
}
