using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for JSON → GPL (GIMP palette).</summary>
public sealed class JsonToGplLogic : ConversionPairLogicBase
{
    public override string From => "json";
    public override string To => "gpl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "JSON to GPL (GIMP palette)";
}
