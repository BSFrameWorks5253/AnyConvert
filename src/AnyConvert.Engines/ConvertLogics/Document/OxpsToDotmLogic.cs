using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for OpenXPS → DOTM.</summary>
public sealed class OxpsToDotmLogic : ConversionPairLogicBase
{
    public override string From => "oxps";
    public override string To => "dotm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "OpenXPS to DOTM";
}
