using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for ODT → DOTM.</summary>
public sealed class OdtToDotmLogic : ConversionPairLogicBase
{
    public override string From => "odt";
    public override string To => "dotm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "ODT to DOTM";
}
