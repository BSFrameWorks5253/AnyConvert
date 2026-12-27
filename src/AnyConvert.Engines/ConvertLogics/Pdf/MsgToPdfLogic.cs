using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for MSG → PDF.</summary>
public sealed class MsgToPdfLogic : ConversionPairLogicBase
{
    public override string From => "msg";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "MSG to PDF";
}
