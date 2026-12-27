using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for P7M → DOTM.</summary>
public sealed class P7mToDotmLogic : ConversionPairLogicBase
{
    public override string From => "p7m";
    public override string To => "dotm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "P7M to DOTM";
}
