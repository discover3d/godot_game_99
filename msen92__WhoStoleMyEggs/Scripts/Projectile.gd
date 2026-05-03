extends RigidBody2D

# Called when the node enters the scene tree for the first time.
func _ready():
	pass # Replace with function body.

func _on_VisibilityNotifier2D_screen_exited():
	queue_free()

func _on_Area2D_body_entered(body):
	if body.is_in_group('non_flammable'):
		self.queue_free()
	elif body.is_in_group("projectiles") and body != self:
		body.queue_free()
