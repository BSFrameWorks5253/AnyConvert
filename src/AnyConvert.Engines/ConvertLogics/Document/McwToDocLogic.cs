using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for MacWrite → DOC.</summary>
public sealed class McwToDocLogic : ConversionPairLogicBase
{
    public override string From => "mcw";
    public override string To => "doc";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "MacWrite to DOC";
}
