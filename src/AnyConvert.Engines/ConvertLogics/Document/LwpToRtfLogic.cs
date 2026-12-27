using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for LWP → RTF.</summary>
public sealed class LwpToRtfLogic : ConversionPairLogicBase
{
    public override string From => "lwp";
    public override string To => "rtf";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "LWP to RTF";
}
