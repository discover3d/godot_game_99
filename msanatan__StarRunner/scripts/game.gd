extends Node3D

@onready var laser_container = get_node("LaserContainer")
@onready var laser_scene = preload("res://scenes/laser.tscn")

# Called when the node enters the scene tree for the first time.
func _ready():
	pass # Replace with function body.


# Called every frame. 'delta' is the elapsed time since the previous frame.
func _process(delta):
	if Input.is_action_just_pressed("quit"):
		get_tree().quit()
	elif Input.is_action_just_pressed("reset"):
		get_tree().reload_current_scene()


func _on_player_player_shoot(laser_spawn_point_01, laser_spawn_point_02):
	var laser_instance_1 = laser_scene.instantiate()
	var laser_instance_2 = laser_scene.instantiate()
	laser_container.add_child(laser_instance_1)
	laser_container.add_child(laser_instance_2)
	laser_instance_1.global_position = laser_spawn_point_01.global_position
	laser_instance_2.global_position = laser_spawn_point_02.global_position
