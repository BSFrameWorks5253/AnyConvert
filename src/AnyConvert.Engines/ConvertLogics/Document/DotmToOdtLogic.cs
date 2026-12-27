using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOTM → ODT.</summary>
public sealed class DotmToOdtLogic : ConversionPairLogicBase
{
    public override string From => "dotm";
    public override string To => "odt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOTM to ODT";
}
