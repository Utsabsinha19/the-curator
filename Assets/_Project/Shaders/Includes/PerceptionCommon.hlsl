#ifndef THE_QUIET_CURATOR_PERCEPTION_COMMON_INCLUDED
#define THE_QUIET_CURATOR_PERCEPTION_COMMON_INCLUDED

// Global shader property driven by PerceptionShaderDriver.
float _PerceptionBlend;

// Subtle, restrained perception response:
// - Raw (0.0): slight desaturation and cool micro-contrast
// - Curated (1.0): subtle warmth and softened harshness
void ApplyPerceptionColorResponse_float(float3 inputColor, float blend, out float3 outColor)
{
    float luma = dot(inputColor, float3(0.2126, 0.7152, 0.0722));
    float3 rawColor = lerp(luma.xxx, inputColor, 0.90) * float3(0.97, 0.99, 1.02);
    float3 curatedColor = lerp(luma.xxx, inputColor, 1.03) * float3(1.03, 1.01, 0.97);
    outColor = lerp(rawColor, curatedColor, saturate(blend));
}

#endif
