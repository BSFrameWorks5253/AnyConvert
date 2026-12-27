using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for MacWrite → EML.</summary>
public sealed class McwToEmlLogic : ConversionPairLogicBase
{
    public override string From => "mcw";
    public override string To => "eml";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "MacWrite to EML";
}
