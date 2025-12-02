shader_type canvas_item;


uniform float speed = 0.02;

void vertex() {
}

void fragment() {
    vec2 uv = UV;
	// deslocamento
    uv.x += TIME * speed;
	// repete a textura infinitamente
	uv = fract(uv);
	
    COLOR = texture(TEXTURE, uv);
}

//void light() {
//	// Called for every pixel for every light affecting the CanvasItem.
//	// Uncomment to replace the default light processing function with this one.
//}
