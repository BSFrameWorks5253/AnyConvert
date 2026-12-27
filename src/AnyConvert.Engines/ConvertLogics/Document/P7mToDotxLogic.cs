using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for P7M → DOTX.</summary>
public sealed class P7mToDotxLogic : ConversionPairLogicBase
{
    public override string From => "p7m";
    public override string To => "dotx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "P7M to DOTX";
}
