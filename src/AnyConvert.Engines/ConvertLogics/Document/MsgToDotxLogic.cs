using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for MSG → DOTX.</summary>
public sealed class MsgToDotxLogic : ConversionPairLogicBase
{
    public override string From => "msg";
    public override string To => "dotx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "MSG to DOTX";
}
