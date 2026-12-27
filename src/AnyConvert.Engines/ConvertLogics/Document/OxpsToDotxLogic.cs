using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for OpenXPS → DOTX.</summary>
public sealed class OxpsToDotxLogic : ConversionPairLogicBase
{
    public override string From => "oxps";
    public override string To => "dotx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "OpenXPS to DOTX";
}
