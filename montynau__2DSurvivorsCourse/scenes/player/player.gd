extends CharacterBody2D

@export var MAX_SPEED: int = 100

func _ready():
	pass


func _process(delta):
	var movement_vector: Vector2 = get_movement_vector()
	var direction: Vector2 = movement_vector.normalized()
	velocity = direction * MAX_SPEED
	move_and_slide()


func get_movement_vector():
	var x_movement: int = Input.get_action_strength("move_right") - Input.get_action_strength("move_left")
	var y_movement: int = Input.get_action_strength("move_down") - Input.get_action_strength("move_up")
	var movement_vector: Vector2 = Vector2(x_movement,y_movement)
	return movement_vector
