using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for ODT → DOTX.</summary>
public sealed class OdtToDotxLogic : ConversionPairLogicBase
{
    public override string From => "odt";
    public override string To => "dotx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "ODT to DOTX";
}
