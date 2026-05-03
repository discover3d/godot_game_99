@tool
extends MarginContainer

var icon: Texture2D:
	set(v): %TextureRect.texture = v

var text: String:
	set(v): %Label.text = v

func _ready() -> void:
	%Panel["theme_override_styles/panel"].bg_color = EditorInterface.get_editor_theme().get_color("prop_category", "Editor")
