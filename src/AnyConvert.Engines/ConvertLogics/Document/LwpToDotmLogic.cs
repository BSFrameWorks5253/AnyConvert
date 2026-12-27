using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for LWP → DOTM.</summary>
public sealed class LwpToDotmLogic : ConversionPairLogicBase
{
    public override string From => "lwp";
    public override string To => "dotm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "LWP to DOTM";
}
