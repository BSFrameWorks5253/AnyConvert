using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for M4B → M4R.</summary>
public sealed class M4bToM4rLogic : ConversionPairLogicBase
{
    public override string From => "m4b";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "M4B to M4R";
}
