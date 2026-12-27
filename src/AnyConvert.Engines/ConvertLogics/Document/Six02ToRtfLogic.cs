using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for T602 → RTF.</summary>
public sealed class Six02ToRtfLogic : ConversionPairLogicBase
{
    public override string From => "602";
    public override string To => "rtf";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "T602 to RTF";
}
