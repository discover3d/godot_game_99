extends Camera3D

var max_speed : float = 0.1
@export var accel : float

var forwards_speed : float = 0.0
var sidewards_speed : float = 0.0

# Called when the node enters the scene tree for the first time.
func _ready():
	pass # Replace with function body.

func _process(delta):
	# Forwards
	var forwards_decel = true
	
	if Input.is_action_pressed("Forwards"):
		forwards_speed += accel * delta
		forwards_decel = false
		
	if Input.is_action_pressed("Backwards"):
		forwards_speed -= accel * delta
		forwards_decel = false

	forwards_speed = clamp(forwards_speed, -max_speed, max_speed)
	transform.origin -= global_transform.basis.z * forwards_speed
	
	if forwards_decel:
		if forwards_speed > 0.0:
			forwards_speed -= accel * delta
			forwards_speed = max(forwards_speed, 0.0)
		if forwards_speed < 0.0:
			forwards_speed += accel * delta
			forwards_speed = min(forwards_speed, 0.0)

	# Sidewards
	
	var sidewards_decel = true
	
	if Input.is_action_pressed("Left"):
		sidewards_speed += accel * delta
		sidewards_decel = false
		
	if Input.is_action_pressed("Right"):
		sidewards_speed -= accel * delta
		sidewards_decel = false

	sidewards_speed = clamp(sidewards_speed, -max_speed, max_speed)
	transform.origin -= global_transform.basis.x * sidewards_speed
	
	if sidewards_decel:
		if sidewards_speed > 0.0:
			sidewards_speed -= accel * delta
			sidewards_speed = max(sidewards_speed, 0.0)
		if sidewards_speed < 0.0:
			sidewards_speed += accel * delta
			sidewards_speed = min(sidewards_speed, 0.0)
