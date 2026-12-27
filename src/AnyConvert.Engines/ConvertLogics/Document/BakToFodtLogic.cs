using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for BAK → FODT.</summary>
public sealed class BakToFodtLogic : ConversionPairLogicBase
{
    public override string From => "bak";
    public override string To => "fodt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "BAK to FODT";
}
