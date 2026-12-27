using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for ABW → RTF.</summary>
public sealed class AbwToRtfLogic : ConversionPairLogicBase
{
    public override string From => "abw";
    public override string To => "rtf";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "ABW to RTF";
}
