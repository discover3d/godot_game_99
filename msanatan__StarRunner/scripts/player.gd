extends CharacterBody3D

signal player_shoot

@export var speed: float = 8.0
@export var roll_speed: float = 15.0 # How fast the ship rolls from side to side
@export var pitch_speed: float = 15.0 # How fast the ship pitches up or down
var target_rotation: Vector3 = Vector3(0, 180, 0)
var direction: Vector3 = Vector3.ZERO
var laser_rotation: Vector3 = Vector3(-90, 0, 0)
@onready var laser_spawn_point_01 = $LaserSpawnPoint01
@onready var laser_spawn_point_02 = $LaserSpawnPoint02


func _physics_process(delta):
	if direction:
		velocity.x = direction.x * speed
		velocity.y = direction.y * speed
	else:
		velocity.x = move_toward(velocity.x, 0, speed)
		velocity.y = move_toward(velocity.y, 0, speed)

	move_and_slide()
	
	# Smoothly rotate ship to target rotation
	rotation_degrees = rotation_degrees.lerp(target_rotation, 0.1)


func _process(delta):
	direction = Vector3.ZERO
	if Input.is_action_pressed("move_up"):
		direction.y = 1
	elif Input.is_action_pressed("move_down"):
		direction.y = -1
	if Input.is_action_pressed("move_left"):
		direction.x = -1
	elif Input.is_action_pressed("move_right"):
		direction.x = 1

	if direction != Vector3.ZERO:
		direction = direction.normalized()
	
	# Determine the desired rotation based on direction
	target_rotation.x = -pitch_speed * direction.y  # Pitch
	target_rotation.z = roll_speed * direction.x    # Roll
		
	if Input.is_action_pressed("shoot"):
		shoot()


func shoot():
	emit_signal("player_shoot", laser_spawn_point_01, laser_spawn_point_02)
	
