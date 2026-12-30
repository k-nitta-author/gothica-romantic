shader_type canvas_item;

// This shader is for use when an entity gets hit
// and flashes white or some other color briefly

uniform vec4 flash_color : source_color = vec4(1, 1, 1, 1);
uniform float flash_intensity : hint_range(0, 1) = 0.5;
uniform float flash_duration : hint_range(0, 2) = 0.2;
uniform float time_passed;

void fragment() {
    // Sample the texture color at the current UV coordinate
    vec4 tex = texture(TEXTURE, UV);

    // Calculate the flash effect intensity based on time passed and flash duration
    float flash_effect = smoothstep(0.0, flash_duration, time_passed) * flash_intensity;

    // Blend the original texture color with the flash color based on the flash effect intensity
    vec4 flash = mix(tex, flash_color, flash_effect);

    // Set the output color, preserving the original texture's alpha value
    COLOR = vec4(flash.rgb, tex.a);
}
