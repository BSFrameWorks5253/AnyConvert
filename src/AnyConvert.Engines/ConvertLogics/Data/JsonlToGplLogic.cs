using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for JSON Lines → GPL (GIMP palette).</summary>
public sealed class JsonlToGplLogic : ConversionPairLogicBase
{
    public override string From => "jsonl";
    public override string To => "gpl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "JSON Lines to GPL (GIMP palette)";
}
