using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for P7M → DOCM.</summary>
public sealed class P7mToDocmLogic : ConversionPairLogicBase
{
    public override string From => "p7m";
    public override string To => "docm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "P7M to DOCM";
}
