using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for PST → DOTM.</summary>
public sealed class PstToDotmLogic : ConversionPairLogicBase
{
    public override string From => "pst";
    public override string To => "dotm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "PST to DOTM";
}
