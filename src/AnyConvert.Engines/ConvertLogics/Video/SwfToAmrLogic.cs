using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → AMR.</summary>
public sealed class SwfToAmrLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to AMR";
}
