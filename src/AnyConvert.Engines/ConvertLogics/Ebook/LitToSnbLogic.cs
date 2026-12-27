using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for LIT → SNB.</summary>
public sealed class LitToSnbLogic : ConversionPairLogicBase
{
    public override string From => "lit";
    public override string To => "snb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "LIT to SNB";
}
