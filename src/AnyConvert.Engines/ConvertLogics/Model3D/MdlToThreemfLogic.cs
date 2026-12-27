using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for Source model (MDL) → 3MF.</summary>
public sealed class MdlToThreemfLogic : ConversionPairLogicBase
{
    public override string From => "mdl";
    public override string To => "3mf";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "Source model (MDL) to 3MF";
}
