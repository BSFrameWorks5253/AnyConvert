using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for OpenXPS → RTF.</summary>
public sealed class OxpsToRtfLogic : ConversionPairLogicBase
{
    public override string From => "oxps";
    public override string To => "rtf";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "OpenXPS to RTF";
}
