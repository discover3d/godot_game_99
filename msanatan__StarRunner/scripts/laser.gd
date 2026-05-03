extends Area3D

@export var speed: float = 12.0
@export var max_distance: float = 80.0

func _physics_process(delta):
	global_position.z -= speed * delta


# Called every frame. 'delta' is the elapsed time since the previous frame.
func _process(delta):
	if Vector3.ZERO.distance_to(global_position) >= max_distance:
		queue_free()
