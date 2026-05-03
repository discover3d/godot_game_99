extends RichTextLabel

@export	var mouse_out:Color
@export	var mouse_over:Color

func _on_mouse_entered():
	set_scale(Vector2(1.25,1.25))
	set_modulate(mouse_over)


func _on_mouse_exited():
	set_scale(Vector2(1.0,1.0))
	set_modulate(mouse_out)
