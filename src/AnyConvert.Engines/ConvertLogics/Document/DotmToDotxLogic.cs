using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOTM → DOTX.</summary>
public sealed class DotmToDotxLogic : ConversionPairLogicBase
{
    public override string From => "dotm";
    public override string To => "dotx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOTM to DOTX";
}
