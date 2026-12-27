using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for GenBank → JSON.</summary>
public sealed class GbToJsonLogic : ConversionPairLogicBase
{
    public override string From => "gb";
    public override string To => "json";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "GenBank to JSON";
}
