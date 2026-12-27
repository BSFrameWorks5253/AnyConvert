using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for XML → ACT (Adobe Color Table).</summary>
public sealed class XmlToActLogic : ConversionPairLogicBase
{
    public override string From => "xml";
    public override string To => "act";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "XML to ACT (Adobe Color Table)";
}
