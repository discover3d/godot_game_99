extends Node2D

@onready var app_start_time = Time.get_ticks_msec()
@onready var mouse_entered_start_time = 0
@onready var rich_text_label = $"../RichTextLabel"

func _process(delta):
	if(mouse_entered_start_time!=0):
		if((Time.get_ticks_msec()-mouse_entered_start_time) > 3000):
			rich_text_label.text = "DO STUFF!"
	
@export	var mouse_out:Color
@export	var mouse_over:Color

func _on_area_2d_mouse_entered():
	mouse_entered_start_time = Time.get_ticks_msec()
	set_scale(Vector2(1.25,1.25))
	print("Stuff?")
	set_modulate(mouse_over)

func _on_area_2d_mouse_exited():
	mouse_entered_start_time = 0
	set_scale(Vector2(1.0,1.0))
	set_modulate(mouse_out)
