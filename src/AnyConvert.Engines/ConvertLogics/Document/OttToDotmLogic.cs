using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for OTT → DOTM.</summary>
public sealed class OttToDotmLogic : ConversionPairLogicBase
{
    public override string From => "ott";
    public override string To => "dotm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "OTT to DOTM";
}
