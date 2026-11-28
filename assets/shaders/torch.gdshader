shader_type canvas_item;

uniform vec3 color_to_glow : source_color = vec3(0,0,0);
uniform vec3 color_multiply : source_color = vec3(0,0,0);
uniform float threshold = 0.1;

void fragment() {
	float difference = distance(COLOR.rgb, color_to_glow);
	float within_threshold = step(difference, threshold);
	float glow_intensity = max((sin(TIME)+1.0)/2.0 * 6.0, 1.0);
	COLOR.rgb = mix(COLOR.rgb, (vec3(1.0, 1.0, 1.0)*glow_intensity), within_threshold);
}
