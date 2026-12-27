using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Property list → Final Cut Pro 7 XML (Premiere).</summary>
public sealed class PlistToFcp7xmlLogic : ConversionPairLogicBase
{
    public override string From => "plist";
    public override string To => "fcp7xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Property list to Final Cut Pro 7 XML (Premiere)";
}
