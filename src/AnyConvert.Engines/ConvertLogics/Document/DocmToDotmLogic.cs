using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOCM → DOTM.</summary>
public sealed class DocmToDotmLogic : ConversionPairLogicBase
{
    public override string From => "docm";
    public override string To => "dotm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOCM to DOTM";
}
