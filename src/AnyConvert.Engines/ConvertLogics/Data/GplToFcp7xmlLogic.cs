using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for GPL (GIMP palette) → Final Cut Pro 7 XML (Premiere).</summary>
public sealed class GplToFcp7xmlLogic : ConversionPairLogicBase
{
    public override string From => "gpl";
    public override string To => "fcp7xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "GPL (GIMP palette) to Final Cut Pro 7 XML (Premiere)";
}
