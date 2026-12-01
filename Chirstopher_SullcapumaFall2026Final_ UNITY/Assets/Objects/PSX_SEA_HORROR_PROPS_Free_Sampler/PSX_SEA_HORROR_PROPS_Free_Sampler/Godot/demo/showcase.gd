extends Node3D
## Demo scene script of PSX Sea Horror Props by bitkiln (https://bitkiln.itch.io), used by both demo scenes:
## showcase.tscn (every prop of the pack in rows per category, with its name) and pier_night.tscn (a small
## night pier dressed with the props). Keys: P PSX shader on/off, 1 vertex snapping, 2 affine texture mapping,
## 3 15-bit colour + dithering, 4 virtual resolution, L labels, Tab the other scene, H help.
## The camera keys are in fly_camera.gd.

const PSX := preload("res://shaders/apply_psx.gd")
const RESOLUTIONS := [240.0, 480.0, 120.0]
const MOVE_KEYS := "WASD / arrows move    mouse look (click)    Shift faster    F walk / fly    E Q up / down    Esc free the mouse"

@export var psx_enabled := true
@export var title := "PSX SEA HORROR PROPS"
@export var subtitle := ""
@export var room_min := Vector3.ZERO
@export var room_max := Vector3.ZERO
## The scene that Tab opens (the other demo scene) and its name in the help line.
@export_file("*.tscn") var other_scene := ""
@export var other_scene_name := ""

var _labels_visible := true
var _fps_wait := 0.0

@onready var _camera = $Camera
@onready var _help: Label = $HUD/Help
@onready var _status: Label = $HUD/Status


func _ready() -> void:
	var keys := "P PSX shader on / off    1 vertex snapping    2 affine textures    3 15-bit colour    4 resolution"
	if not get_tree().get_nodes_in_group("labels").is_empty():
		keys += "    L labels"
	if other_scene != "":
		keys += "    Tab " + (other_scene_name if other_scene_name != "" else other_scene.get_file().get_basename())
	_help.text = title + ("   " + subtitle if subtitle != "" else "") + "\n" + MOVE_KEYS + "\n" + keys + "    H help"
	set_psx(psx_enabled)


## Turns the PSX shader on or off for the whole scene.
func set_psx(on: bool) -> void:
	psx_enabled = on
	if on:
		PSX.apply(self)
	else:
		PSX.restore(self)
	_sync_extra()
	_update_status()


## Shader materials that apply_psx.gd does not convert (the animated sea, group "psx_extra") follow the PSX
## switch, the snapping key and the virtual resolution.
func _sync_extra() -> void:
	for n in get_tree().get_nodes_in_group("psx_extra"):
		var mi := n as MeshInstance3D
		if mi == null or mi.mesh == null:
			continue
		for s in mi.mesh.get_surface_count():
			var m := mi.get_active_material(s) as ShaderMaterial
			if m != null:
				m.set_shader_parameter("vertex_snap", psx_enabled and bool(PSX.settings["vertex_snap"]))
				m.set_shader_parameter("snap_resolution", PSX.settings["snap_resolution"])


func _unhandled_input(event: InputEvent) -> void:
	var key := event as InputEventKey
	if key == null or not key.pressed or key.echo:
		return
	match key.keycode:
		KEY_P:
			set_psx(not psx_enabled)
		KEY_1:
			PSX.set_setting("vertex_snap", not PSX.settings["vertex_snap"])
		KEY_2:
			PSX.set_setting("affine_strength", 0.0 if PSX.settings["affine_strength"] > 0.0 else 1.0)
		KEY_3:
			var on: bool = not PSX.settings["color_15bit"]
			PSX.set_setting("color_15bit", on)
			PSX.set_setting("dithering", on)
		KEY_4:
			var i := RESOLUTIONS.find(PSX.settings["snap_resolution"])
			PSX.set_setting("snap_resolution", RESOLUTIONS[(i + 1) % RESOLUTIONS.size()])
		KEY_L:
			_labels_visible = not _labels_visible
			get_tree().call_group("labels", "set_visible", _labels_visible)
		KEY_H:
			_help.visible = not _help.visible
		KEY_TAB:
			if other_scene != "" and ResourceLoader.exists(other_scene):
				get_viewport().set_input_as_handled()
				get_tree().change_scene_to_file(other_scene)
			return
		_:
			return
	_sync_extra()
	_update_status()
	get_viewport().set_input_as_handled()


func _process(delta: float) -> void:
	_fps_wait -= delta
	if _fps_wait <= 0.0:
		_fps_wait = 0.5
		_update_status()


func _update_status() -> void:
	if not is_node_ready():
		return
	var s := "PSX shader %s" % ("ON" if psx_enabled else "OFF")
	if psx_enabled:
		s += "    snap %s    affine %s    15-bit %s    %d lines" % [
			"on" if PSX.settings["vertex_snap"] else "off",
			"on" if PSX.settings["affine_strength"] > 0.0 else "off",
			"on" if PSX.settings["color_15bit"] else "off",
			int(PSX.settings["snap_resolution"])]
	s += "    |    %s    |    %d fps" % ["fly" if _camera.get("flying") else "walk", Engine.get_frames_per_second()]
	_status.text = s
