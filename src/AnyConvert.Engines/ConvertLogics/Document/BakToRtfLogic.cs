using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for BAK → RTF.</summary>
public sealed class BakToRtfLogic : ConversionPairLogicBase
{
    public override string From => "bak";
    public override string To => "rtf";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "BAK to RTF";
}
