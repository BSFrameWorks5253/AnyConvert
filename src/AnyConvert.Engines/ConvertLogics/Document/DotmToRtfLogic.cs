using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOTM → RTF.</summary>
public sealed class DotmToRtfLogic : ConversionPairLogicBase
{
    public override string From => "dotm";
    public override string To => "rtf";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOTM to RTF";
}
