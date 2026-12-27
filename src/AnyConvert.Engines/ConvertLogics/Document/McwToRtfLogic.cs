using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for MacWrite → RTF.</summary>
public sealed class McwToRtfLogic : ConversionPairLogicBase
{
    public override string From => "mcw";
    public override string To => "rtf";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "MacWrite to RTF";
}
