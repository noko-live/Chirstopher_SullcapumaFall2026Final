PSX SEA HORROR PROPS - FREE SAMPLER
by bitkiln  -  https://bitkiln.itch.io
Retro game assets, fired in the kiln.

10 low-poly PS1-style props from PSX Sea Horror Props, free for personal and commercial
projects (see LICENSE.txt), with the same formats and the same Godot 4 demo as the full pack.

THE FULL PACK: 126 props in 10 categories, 48,317 triangles:
      Docks & Pier (14), Shore (11), Boats & Deck (14), Ship Interior (12), Lighthouse (12), Cannery
      (12), Village (12), Deep Station (12), Abyss Growth (12), Items & Tools (15).
Get it at https://bitkiln.itch.io/psx-sea-horror-props and thank you for trying the sampler!

CONTENTS (counted by the build)
- 10 props in 6 categories, 4,714 triangles in total (214 to 841 per prop, 471 on average)
- 1 prop with glowing (emissive) parts, 1 with cut-out (alpha) parts
- textures: 64 px (1), 128 px (9)
- every prop as GLB (texture inside) and as OBJ + MTL + PNG (the PNG is the texture, ready to edit)
- Godot 4.3 demo project: a showcase room with every prop, a night pier scene and a PSX shader
  (vertex snapping, affine texture mapping, 15-bit colour + dithering) for your own scenes
- Catalog: props list (CSV + Markdown), a contact sheet of every category and an index sheet

PROPS (size = width x height x depth in metres)

DOCKS & PIER  -  5 props  (folder "docks")
  bollard_iron     0.46 x 0.53 x 0.46 m  Cast-iron mooring bollard on a bolted plate
  lobster_trap     0.98 x 0.43 x 0.60 m  Wooden lath lobster trap with net ends and a marker float [cut-out]
  rope_coil        0.76 x 0.27 x 0.96 m  Coil of thick mooring rope with the loose end trailing out
  buoy_mooring     0.90 x 1.06 x 0.88 m  Steel mooring buoy in faded red and white with a lifting ring, fouled
                                         below the waterline
  fish_crate_full  0.60 x 0.33 x 0.42 m  Slatted wooden fish box heaped with silver fish on crushed ice

BOATS & DECK  -  1 prop  (folder "boats")
  ship_wheel  0.84 x 1.38 x 0.47 m  Wooden ship's wheel with turned spokes and a brass hub on a pedestal

LIGHTHOUSE  -  1 prop  (folder "lighthouse")
  storm_lantern  0.22 x 0.38 x 0.18 m  Red hurricane storm lantern, lit [glow]

DEEP STATION  -  1 prop  (folder "station")
  diving_helmet  0.44 x 0.49 x 0.45 m  Copper standard diving helmet with brass ports, cracked faceplate

ABYSS GROWTH  -  1 prop  (folder "abyss")
  barnacle_cluster  0.49 x 0.22 x 0.39 m  Clump of big barnacles on a lump of fleshy growth

ITEMS & TOOLS  -  1 prop  (folder "items")
  flare_gun  0.24 x 0.047 x 0.18 m  Orange 26.5 mm signal flare pistol

FOLDERS
  Models/GLB/<category>/<name>.glb       one mesh, texture inside (nearest filtering)
  Models/OBJ/<category>/<name>/          <name>.obj + <name>.mtl + <name>.png (texture)
  Godot/                                 Godot 4.3 demo project (open Godot/project.godot)
  Catalog/props.csv, Catalog/props.md    name, category, triangles, size in metres, description
  Catalog/<category>.png, index.png      contact sheet of each category, all props on one sheet

UNITS AND ORIENTATION
- 1 unit = 1 metre, real-world sizes (a mooring bollard is about half a metre high, a fish crate 0.6 m
  long).
- +Y is up and the front of every prop faces +Z (the glTF convention).
- The origin is the centre of the footprint on the floor (y = 0): place a prop on a floor point and
  it stands on it.
- Wall props have their origin at the mount point with their back on the wall (z = 0, facing +Z);
  ceiling props hang down from their mount point (y = 0).
- Props marked "wall mount" or "ceiling mount" in the list above go on a wall or ceiling point, not
  on a floor point: their origin is the mount point and part of the prop is below it.
- Long things that lie on the floor (oar, harpoon, boat hook...) lie along X; hand items lie flat.
- Nothing to apply or fix: rotation 0 and scale 1 everywhere.

FORMATS
- GLB (glTF 2.0 binary): one file per prop with the texture inside and a nearest sampler.
  Use GLB whenever your engine reads glTF.
- OBJ + MTL + PNG: the same mesh, normals and UVs. The MTL names the texture (map_Kd).
- PNG textures: 64 or 128 px, RGBA where a prop has cut-outs. Show them with nearest filtering.
- Triangles only. Hard edges have split vertices, round parts share vertices (smooth normals).

GLOWING PARTS AND CUT-OUTS
- Glowing parts (lamp glass, flames, screens, lenses, glowing growth) are a second material
  "<name>_glow" with the texture as emission (GLB: emissiveTexture, OBJ/MTL: map_Ke). They glow on
  their own but do not light the scene: add a small light next to them (the demo does).
- Cut-out parts (nets, mesh, rope fringes, smoke) use alpha mask / alpha scissor with cutoff 0.5 and
  are double-sided (GLB: alphaMode MASK, OBJ/MTL: map_d). Use alpha test, not alpha blending.

GODOT 4 (4.3 or newer)
1. Open Godot/project.godot and press F5. The showcase room shows every prop with its name.
   Tab opens the second scene, a night pier dressed with the props (demo/pier_night.tscn).
     WASD / arrows  move              mouse    look (click to capture the mouse)
     Shift          faster            Esc      free the mouse
     F              walk / fly        E, Q     up / down while flying
     P              PSX shader on / off
     1  vertex snapping     2  affine texture mapping     3  15-bit colour + dithering
     4  virtual resolution (240 / 480 / 120 lines)        L  name labels     H  help
     Tab  showcase / night pier
   The demo uses the Compatibility renderer, so it runs on almost any GPU. The shader works the
   same in Forward+ and Mobile.
2. Your own project: copy Godot/psx_sea_horror_props/ and Godot/shaders/ into it.
   Import settings: the demo imports GLB files with "Embedded Image Handling: Embed as Uncompressed",
   so the pixel textures stay sharp and lossless. Do the same in your project: copy the
   [importer_defaults] block of Godot/project.godot into your project.godot before you add the models
   (it applies project-wide, to every scene and texture you import later), or select only the .glb
   files, set that option in the Import dock and click Reimport.
   Then drag a .glb into a scene, or in code:
     var prop = load("res://psx_sea_horror_props/docks/bollard_iron.glb").instantiate()
3. The PSX look in your own scenes:
     const PSX := preload("res://shaders/apply_psx.gd")
     PSX.apply(self)                               # every material under this node -> PSX shader
     PSX.restore(self)                             # back to the original materials
     PSX.set_setting("snap_resolution", 480.0)    # change a setting on every PSX material
   Or make a ShaderMaterial with shaders/psx_lit.gdshader (psx_lit_double_sided.gdshader for
   double-sided surfaces) and set its albedo_texture.
4. Collisions: right-click the .glb > New Inherited Scene (or turn on Editable Children), select the
   MeshInstance3D and use Mesh > Create Collision Shape (a box or a convex shape is enough for most
   props), then save the scene and use it instead of the .glb.

THE PSX SHADER (Godot/shaders/psx_lit.gdshader)
- Vertex snapping: every vertex snaps to the pixel grid of a low virtual resolution (snap_resolution,
  240 lines by default, the width follows the window). The console had no sub-pixel precision, so
  polygons jittered as the camera moved.
- Affine texture mapping: textures are interpolated in screen space without perspective correction,
  so they swim and bend on large or close polygons. affine_strength goes from 0 (correct) to 1.
- Nearest texture sampling without mipmaps: every texel stays a sharp square.
- 15-bit colour and dithering: the surface colour is reduced to 5 bits per channel with a 4 x 4
  ordered dither the size of the virtual pixels (color_15bit, dithering, dither_strength).
- Emission for flames, bulbs and screens, alpha scissor for cut-outs, back-face or no culling.
- Lights and fog come from Godot: diffuse only, no specular highlights, like the console.
  Depth fog (Environment > Fog > Mode: Depth) hides the draw distance the classic way.
apply_psx.gd keeps the albedo colour and texture, UV scale, vertex colours, emission (colour, texture,
energy), alpha scissor, unshaded mode and cull mode of every material. Alpha-blended materials stay
as they are. All instances of a model share one PSX material.

UNITY
- Import the GLB files with a glTF importer such as glTFast (Package Manager), or import the OBJ
  folders (each OBJ has its MTL and PNG next to it). 1 unit = 1 metre, the same as Unity.
- Texture settings: Filter Mode Point (no filter), Compression None. Mipmaps off for the full look.
- Cut-out props: Alpha Clipping on (threshold 0.5) and Render Face Both.
- Glowing parts (material "<name>_glow"): turn on Emission with the same texture as emission map.

UNREAL ENGINE
- Import the GLB files (glTF importer, Unreal 5) or the OBJ files. Unreal works in centimetres: the
  glTF importer converts metres for you; for OBJ set the import uniform scale to 100.
- Texture settings: Filter Nearest, Compression Settings UserInterface2D (RGBA) or no compression,
  Mip Gen Settings NoMipmaps for the crisp look, Texture Group Pixels2D.
- Cut-outs: Blend Mode Masked, Two Sided. Glowing parts: the texture into Emissive Color.

BLENDER
- File > Import > glTF 2.0 (.glb): mesh, texture and materials come in, with Closest (nearest)
  interpolation on the texture.
- File > Import > Wavefront (.obj) works too, with the default axes (forward -Z, up Y). Then set the
  Image Texture node of each material to Closest interpolation (it imports as Linear).

OTHER ENGINES
- Any engine or tool that reads glTF 2.0 or OBJ: three.js, Bevy, Defold, Stride and more.
  If your engine works in centimetres and its importer does not convert, import with scale 100.
- Use point / nearest filtering, no texture compression and alpha test (not blending) for cut-outs.

TIPS
- Keep nearest filtering: linear filtering blurs the small textures and the look is gone.
- Keep the textures lossless: VRAM compression (DXT/BC, ETC, ASTC) smears 64-512 px textures.
  In Godot that means "Embed as Uncompressed" for GLB files, or "Lossless" with "Detect 3D: Disabled"
  for PNG files.
- Vertex snapping looks best at 240 to 480 lines. Fewer lines wobble more (try 120 in the demo).
- Big floors and walls warp a lot with affine mapping: split them into smaller polygons, as PS1
  games did, or lower affine_strength for those materials.
- Small textures + low resolution + fog = the PS1 look. Dark blue-grey fog and a few warm lamps make
  a harbor at night.

WORKS WITH THE PSX SEA HORROR TEXTURE PACK
The props come from the same world as the PSX Sea Horror Texture Pack (Saltgrave: the piers, the trawler
SG-117, the lighthouse, the cannery, Deep Station 4) and have a similar pixel size, so walls, floors
and props match. The demo scenes use textures from the free sampler of the PSX Sea Horror Texture Pack
(dock planks, rusty hull plates, pipes, green bulkhead, barnacled pilings, sea wall, wet cobbles, the
animated dark sea, a night sky and a poster), included here for the demo: https://bitkiln.itch.io

LICENSE
See LICENSE.txt. Short version: use the props in any personal or commercial project, but do not
resell or redistribute the models or textures themselves. Credit is appreciated but not required:
"Art by bitkiln".

CONTACT
Questions, problems or prop requests: comment on the itch.io page (https://bitkiln.itch.io)
or write to @bitkiln_assets on X. Thank you for supporting a small creator!
