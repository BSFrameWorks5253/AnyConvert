using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for EML → DOTX.</summary>
public sealed class EmlToDotxLogic : ConversionPairLogicBase
{
    public override string From => "eml";
    public override string To => "dotx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "EML to DOTX";
}
