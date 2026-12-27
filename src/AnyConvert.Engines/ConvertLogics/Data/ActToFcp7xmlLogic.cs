using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for ACT (Adobe Color Table) → Final Cut Pro 7 XML (Premiere).</summary>
public sealed class ActToFcp7xmlLogic : ConversionPairLogicBase
{
    public override string From => "act";
    public override string To => "fcp7xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "ACT (Adobe Color Table) to Final Cut Pro 7 XML (Premiere)";
}
