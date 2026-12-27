using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for GenBank → Final Cut Pro 7 XML (Premiere).</summary>
public sealed class GbToFcp7xmlLogic : ConversionPairLogicBase
{
    public override string From => "gb";
    public override string To => "fcp7xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "GenBank to Final Cut Pro 7 XML (Premiere)";
}
