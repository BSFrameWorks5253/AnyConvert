using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for PST → EML.</summary>
public sealed class PstToEmlLogic : ConversionPairLogicBase
{
    public override string From => "pst";
    public override string To => "eml";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "PST to EML";
}
