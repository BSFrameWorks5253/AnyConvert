using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DFF → AMR.</summary>
public sealed class DffToAmrLogic : ConversionPairLogicBase
{
    public override string From => "dff";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DFF to AMR";
}
