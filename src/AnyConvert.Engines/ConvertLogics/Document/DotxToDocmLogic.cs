using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOTX → DOCM.</summary>
public sealed class DotxToDocmLogic : ConversionPairLogicBase
{
    public override string From => "dotx";
    public override string To => "docm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOTX to DOCM";
}
