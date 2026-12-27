using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOTM → DOCM.</summary>
public sealed class DotmToDocmLogic : ConversionPairLogicBase
{
    public override string From => "dotm";
    public override string To => "docm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOTM to DOCM";
}
