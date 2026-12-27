using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for OTT → DOTX.</summary>
public sealed class OttToDotxLogic : ConversionPairLogicBase
{
    public override string From => "ott";
    public override string To => "dotx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "OTT to DOTX";
}
