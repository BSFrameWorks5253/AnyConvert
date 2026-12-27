using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for MSG → ODT.</summary>
public sealed class MsgToOdtLogic : ConversionPairLogicBase
{
    public override string From => "msg";
    public override string To => "odt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "MSG to ODT";
}
