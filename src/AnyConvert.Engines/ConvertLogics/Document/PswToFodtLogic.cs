using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for Pocket Word → FODT.</summary>
public sealed class PswToFodtLogic : ConversionPairLogicBase
{
    public override string From => "psw";
    public override string To => "fodt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "Pocket Word to FODT";
}
