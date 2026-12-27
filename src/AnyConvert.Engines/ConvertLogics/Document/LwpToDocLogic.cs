using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for LWP → DOC.</summary>
public sealed class LwpToDocLogic : ConversionPairLogicBase
{
    public override string From => "lwp";
    public override string To => "doc";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "LWP to DOC";
}
