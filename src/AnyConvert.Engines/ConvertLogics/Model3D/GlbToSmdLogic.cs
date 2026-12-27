using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for GLB → Studiomdl data (SMD).</summary>
public sealed class GlbToSmdLogic : ConversionPairLogicBase
{
    public override string From => "glb";
    public override string To => "smd";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "GLB to Studiomdl data (SMD)";
}
