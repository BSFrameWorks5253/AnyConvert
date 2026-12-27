using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOC → FODT.</summary>
public sealed class DocToFodtLogic : ConversionPairLogicBase
{
    public override string From => "doc";
    public override string To => "fodt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOC to FODT";
}
