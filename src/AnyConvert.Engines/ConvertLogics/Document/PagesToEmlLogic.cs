using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for Pages → EML.</summary>
public sealed class PagesToEmlLogic : ConversionPairLogicBase
{
    public override string From => "pages";
    public override string To => "eml";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "Pages to EML";
}
