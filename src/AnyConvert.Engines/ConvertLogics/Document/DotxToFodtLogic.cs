using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOTX → FODT.</summary>
public sealed class DotxToFodtLogic : ConversionPairLogicBase
{
    public override string From => "dotx";
    public override string To => "fodt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOTX to FODT";
}
