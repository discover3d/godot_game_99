extends Node2D

signal add_background

# Called when the node enters the scene tree for the first time.
func _ready():
	pass

func _on_Area2D_body_entered(_body):
	emit_signal("add_background")

func _on_VisibilityNotifier2D_screen_exited():
	queue_free()
