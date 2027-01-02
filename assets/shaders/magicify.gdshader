shader_type canvas_item;

uniform vec4 magicify_color : source_color = vec4(0.1804, 0.8235, 1.0, 0.6510);

void vertex() {
	// Called for every vertex the material is visible on.
}

void fragment() {
	COLOR *= magicify_color;
}

//void light() {
//	// Called for every pixel for every light affecting the CanvasItem.
//	// Uncomment to replace the default light processing function with this one.
//}
