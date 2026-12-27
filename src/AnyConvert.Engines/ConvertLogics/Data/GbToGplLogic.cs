using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for GenBank → GPL (GIMP palette).</summary>
public sealed class GbToGplLogic : ConversionPairLogicBase
{
    public override string From => "gb";
    public override string To => "gpl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "GenBank to GPL (GIMP palette)";
}
