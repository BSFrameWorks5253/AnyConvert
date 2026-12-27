using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for RIS references → Final Cut Pro 7 XML (Premiere).</summary>
public sealed class RisToFcp7xmlLogic : ConversionPairLogicBase
{
    public override string From => "ris";
    public override string To => "fcp7xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "RIS references to Final Cut Pro 7 XML (Premiere)";
}
