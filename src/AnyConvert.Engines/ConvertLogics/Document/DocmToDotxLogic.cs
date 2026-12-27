using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOCM → DOTX.</summary>
public sealed class DocmToDotxLogic : ConversionPairLogicBase
{
    public override string From => "docm";
    public override string To => "dotx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOCM to DOTX";
}
