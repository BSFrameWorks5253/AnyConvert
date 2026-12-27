using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for PST → RTF.</summary>
public sealed class PstToRtfLogic : ConversionPairLogicBase
{
    public override string From => "pst";
    public override string To => "rtf";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "PST to RTF";
}
