using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Sogou dictionary → Final Cut Pro 7 XML (Premiere).</summary>
public sealed class ScelToFcp7xmlLogic : ConversionPairLogicBase
{
    public override string From => "scel";
    public override string To => "fcp7xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Sogou dictionary to Final Cut Pro 7 XML (Premiere)";
}
