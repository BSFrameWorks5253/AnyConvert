using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for XPS → RTF.</summary>
public sealed class XpsToRtfLogic : ConversionPairLogicBase
{
    public override string From => "xps";
    public override string To => "rtf";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "XPS to RTF";
}
