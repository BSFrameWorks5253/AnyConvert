using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for PAL (color palette) → XML.</summary>
public sealed class PalToXmlLogic : ConversionPairLogicBase
{
    public override string From => "pal";
    public override string To => "xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "PAL (color palette) to XML";
}
