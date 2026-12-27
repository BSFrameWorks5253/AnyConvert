using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for LWP → DOTX.</summary>
public sealed class LwpToDotxLogic : ConversionPairLogicBase
{
    public override string From => "lwp";
    public override string To => "dotx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "LWP to DOTX";
}
