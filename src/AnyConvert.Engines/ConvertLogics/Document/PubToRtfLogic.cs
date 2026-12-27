using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for PUB → RTF.</summary>
public sealed class PubToRtfLogic : ConversionPairLogicBase
{
    public override string From => "pub";
    public override string To => "rtf";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "PUB to RTF";
}
