using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for LWP → EML.</summary>
public sealed class LwpToEmlLogic : ConversionPairLogicBase
{
    public override string From => "lwp";
    public override string To => "eml";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "LWP to EML";
}
