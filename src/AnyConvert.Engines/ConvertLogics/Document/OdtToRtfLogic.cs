using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for ODT → RTF.</summary>
public sealed class OdtToRtfLogic : ConversionPairLogicBase
{
    public override string From => "odt";
    public override string To => "rtf";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "ODT to RTF";
}
