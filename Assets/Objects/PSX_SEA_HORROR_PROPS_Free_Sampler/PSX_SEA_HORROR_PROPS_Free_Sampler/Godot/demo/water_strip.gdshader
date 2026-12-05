// Animated sea surface of the pier demo (Godot 4.3+, Forward+, Mobile and Compatibility renderers)
// bitkiln - PSX Sea Horror Props - https://bitkiln.itch.io
// Plays the frames of a horizontal texture strip (frame 0 on the left) in world space, stepping like the
// original animation. The demo uses sea_dark from the free sampler of the PSX Sea Horror Texture Pack.
// Vertex snapping follows the PSX shader (apply_psx.gd settings are not linked: set them here).

shader_type spatial;
render_mode blend_mix, depth_draw_opaque, cull_back, diffuse_lambert, specular_disabled;

uniform sampler2D strip_texture : source_color, filter_nearest_mipmap, repeat_enable;
// Number of frames in the strip (texture width / frame width).
uniform int frames : hint_range(1, 64) = 8;
uniform float fps : hint_range(0.0, 60.0) = 6.0;
// Texture repeats per metre in world space.
uniform float world_scale = 0.5;
uniform vec4 albedo_color : source_color = vec4(1.0);
uniform bool vertex_snap = true;
uniform float snap_resolution : hint_range(60.0, 1080.0, 1.0) = 240.0;

varying vec2 world_uv;

void vertex() {
	world_uv = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xz * world_scale;
	vec4 clip = PROJECTION_MATRIX * (MODELVIEW_MATRIX * vec4(VERTEX, 1.0));
	if (vertex_snap && clip.w > 0.0001) {
		vec2 grid = vec2(snap_resolution * VIEWPORT_SIZE.x / max(VIEWPORT_SIZE.y, 1.0), snap_resolution) * 0.5;
		clip.xy = round(clip.xy / clip.w * grid) / grid * clip.w;
	}
	POSITION = clip;
}

void fragment() {
	float n = float(max(frames, 1));
	float f = mod(floor(TIME * fps), n);
	vec2 cell = fract(world_uv);
	vec2 k = vec2(1.0 / n, 1.0);
	vec4 c = textureGrad(strip_texture, vec2((cell.x + f) / n, cell.y), dFdx(world_uv) * k, dFdy(world_uv) * k);
	ALBEDO = c.rgb * albedo_color.rgb;
}
