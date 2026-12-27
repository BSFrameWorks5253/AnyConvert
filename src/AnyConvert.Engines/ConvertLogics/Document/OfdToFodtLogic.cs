using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for OFD → FODT.</summary>
public sealed class OfdToFodtLogic : ConversionPairLogicBase
{
    public override string From => "ofd";
    public override string To => "fodt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "OFD to FODT";
}
