using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for PST → DOTX.</summary>
public sealed class PstToDotxLogic : ConversionPairLogicBase
{
    public override string From => "pst";
    public override string To => "dotx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "PST to DOTX";
}
