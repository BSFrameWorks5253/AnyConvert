using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Final Cut Pro XML → Final Cut Pro 7 XML (Premiere).</summary>
public sealed class FcpxmlToFcp7xmlLogic : ConversionPairLogicBase
{
    public override string From => "fcpxml";
    public override string To => "fcp7xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Final Cut Pro XML to Final Cut Pro 7 XML (Premiere)";
}
