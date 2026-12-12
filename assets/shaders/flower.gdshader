shader_type canvas_item;

uniform bool use_overlay = false;
uniform sampler2D glow_map_tex : filter_nearest;
uniform float glow_strength : hint_range(1.0, 8.0) = 2.5;
uniform float white_threshold : hint_range(0.0, 1.0) = 0.95;

void fragment() {
	vec4 base = texture(TEXTURE, UV);
	if (use_overlay){
	vec4 glowMap = texture(glow_map_tex, UV);
	
	float min_channel = min(glowMap.r, min(glowMap.g, glowMap.b));
	float is_white = step(white_threshold, min_channel) * step(0.5, glowMap.a);
	
	vec3 rgb = base.rgb * mix(1.0, glow_strength, is_white);
	COLOR = vec4(rgb, base.a);
	}
	else{
		COLOR = base;
	}
}

//void light() {
//	// Called for every pixel for every light affecting the CanvasItem.
//	// Uncomment to replace the default light processing function with this one.
//}
