using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for JSON → GenBank.</summary>
public sealed class JsonToGbLogic : ConversionPairLogicBase
{
    public override string From => "json";
    public override string To => "gb";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "JSON to GenBank";
}
