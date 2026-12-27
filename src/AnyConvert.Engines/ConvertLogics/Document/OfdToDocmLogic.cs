using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for OFD → DOCM.</summary>
public sealed class OfdToDocmLogic : ConversionPairLogicBase
{
    public override string From => "ofd";
    public override string To => "docm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "OFD to DOCM";
}
