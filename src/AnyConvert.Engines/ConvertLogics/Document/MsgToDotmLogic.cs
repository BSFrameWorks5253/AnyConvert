using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for MSG → DOTM.</summary>
public sealed class MsgToDotmLogic : ConversionPairLogicBase
{
    public override string From => "msg";
    public override string To => "dotm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "MSG to DOTM";
}
