using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOTX → RTF.</summary>
public sealed class DotxToRtfLogic : ConversionPairLogicBase
{
    public override string From => "dotx";
    public override string To => "rtf";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOTX to RTF";
}
