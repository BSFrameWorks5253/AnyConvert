using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Access database (Jet 4) → Final Cut Pro 7 XML (Premiere).</summary>
public sealed class MdbToFcp7xmlLogic : ConversionPairLogicBase
{
    public override string From => "mdb";
    public override string To => "fcp7xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Access database (Jet 4) to Final Cut Pro 7 XML (Premiere)";
}
