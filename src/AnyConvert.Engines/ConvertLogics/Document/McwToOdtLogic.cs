using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for MacWrite → ODT.</summary>
public sealed class McwToOdtLogic : ConversionPairLogicBase
{
    public override string From => "mcw";
    public override string To => "odt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "MacWrite to ODT";
}
