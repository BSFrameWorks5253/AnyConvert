using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for BAK → DOTX.</summary>
public sealed class BakToDotxLogic : ConversionPairLogicBase
{
    public override string From => "bak";
    public override string To => "dotx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "BAK to DOTX";
}
