using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for HAR → Final Cut Pro 7 XML (Premiere).</summary>
public sealed class HarToFcp7xmlLogic : ConversionPairLogicBase
{
    public override string From => "har";
    public override string To => "fcp7xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "HAR to Final Cut Pro 7 XML (Premiere)";
}
