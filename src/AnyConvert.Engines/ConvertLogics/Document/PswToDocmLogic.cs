using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for Pocket Word → DOCM.</summary>
public sealed class PswToDocmLogic : ConversionPairLogicBase
{
    public override string From => "psw";
    public override string To => "docm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "Pocket Word to DOCM";
}
