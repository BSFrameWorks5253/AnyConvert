using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → AMR.</summary>
public sealed class MovToAmrLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to AMR";
}
