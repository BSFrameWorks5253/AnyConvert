using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for FODT → DOTM.</summary>
public sealed class FodtToDotmLogic : ConversionPairLogicBase
{
    public override string From => "fodt";
    public override string To => "dotm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "FODT to DOTM";
}
