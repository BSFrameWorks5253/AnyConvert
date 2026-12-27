using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for Pocket Word → DOTM.</summary>
public sealed class PswToDotmLogic : ConversionPairLogicBase
{
    public override string From => "psw";
    public override string To => "dotm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "Pocket Word to DOTM";
}
