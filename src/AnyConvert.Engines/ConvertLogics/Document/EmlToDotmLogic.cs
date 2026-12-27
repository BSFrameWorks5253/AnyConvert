using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for EML → DOTM.</summary>
public sealed class EmlToDotmLogic : ConversionPairLogicBase
{
    public override string From => "eml";
    public override string To => "dotm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "EML to DOTM";
}
