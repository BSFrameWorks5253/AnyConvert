using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOTX → DOTM.</summary>
public sealed class DotxToDotmLogic : ConversionPairLogicBase
{
    public override string From => "dotx";
    public override string To => "dotm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOTX to DOTM";
}
