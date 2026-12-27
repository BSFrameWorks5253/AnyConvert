using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for MSG → EML.</summary>
public sealed class MsgToEmlLogic : ConversionPairLogicBase
{
    public override string From => "msg";
    public override string To => "eml";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "MSG to EML";
}
