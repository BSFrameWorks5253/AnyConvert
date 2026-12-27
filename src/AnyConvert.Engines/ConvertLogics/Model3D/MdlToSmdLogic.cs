using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for Source model (MDL) → Studiomdl data (SMD).</summary>
public sealed class MdlToSmdLogic : ConversionPairLogicBase
{
    public override string From => "mdl";
    public override string To => "smd";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "Source model (MDL) to Studiomdl data (SMD)";
}
