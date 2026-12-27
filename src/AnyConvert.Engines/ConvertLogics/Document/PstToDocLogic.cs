using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for PST → DOC.</summary>
public sealed class PstToDocLogic : ConversionPairLogicBase
{
    public override string From => "pst";
    public override string To => "doc";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "PST to DOC";
}
