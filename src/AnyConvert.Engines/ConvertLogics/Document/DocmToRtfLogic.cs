using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOCM → RTF.</summary>
public sealed class DocmToRtfLogic : ConversionPairLogicBase
{
    public override string From => "docm";
    public override string To => "rtf";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOCM to RTF";
}
