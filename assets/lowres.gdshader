shader_type canvas_item;
render_mode unshaded;

uniform sampler2D SCREEN_TEXTURE : hint_screen_texture, filter_linear;
uniform int pixel_size : hint_range(1, 16, 1) = 1;

void fragment() {
	float x  = float(int(FRAGCOORD.x) % pixel_size);
	float y  = float(int(FRAGCOORD.y) % pixel_size);

	x = FRAGCOORD.x + floor(float(pixel_size) / 2.0) - x;
	y = FRAGCOORD.y + floor(float(pixel_size) / 2.0) - y;

	COLOR = texture(SCREEN_TEXTURE, vec2(x, y) * SCREEN_PIXEL_SIZE);
	if(int(y) % 2 == 0) {
		COLOR *= 0.75;
	}
}
