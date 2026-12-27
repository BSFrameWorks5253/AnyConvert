using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOTX → ODT.</summary>
public sealed class DotxToOdtLogic : ConversionPairLogicBase
{
    public override string From => "dotx";
    public override string To => "odt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOTX to ODT";
}
