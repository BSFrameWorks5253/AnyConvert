using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for M4A → M4R.</summary>
public sealed class M4aToM4rLogic : ConversionPairLogicBase
{
    public override string From => "m4a";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "M4A to M4R";
}
