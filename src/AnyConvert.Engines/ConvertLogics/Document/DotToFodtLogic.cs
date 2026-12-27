using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOT → FODT.</summary>
public sealed class DotToFodtLogic : ConversionPairLogicBase
{
    public override string From => "dot";
    public override string To => "fodt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOT to FODT";
}
