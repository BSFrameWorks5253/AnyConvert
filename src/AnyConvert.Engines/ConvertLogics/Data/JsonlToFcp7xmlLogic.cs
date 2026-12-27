using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for JSON Lines → Final Cut Pro 7 XML (Premiere).</summary>
public sealed class JsonlToFcp7xmlLogic : ConversionPairLogicBase
{
    public override string From => "jsonl";
    public override string To => "fcp7xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "JSON Lines to Final Cut Pro 7 XML (Premiere)";
}
