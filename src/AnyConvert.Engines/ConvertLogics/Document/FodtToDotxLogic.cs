using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for FODT → DOTX.</summary>
public sealed class FodtToDotxLogic : ConversionPairLogicBase
{
    public override string From => "fodt";
    public override string To => "dotx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "FODT to DOTX";
}
