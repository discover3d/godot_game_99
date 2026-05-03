extends Node2D

@export var speed = 50
@export var rotation_speed = 1.5
@onready var sprite_2d = $"../Sprite2D"

func move_forward():
	var movement:Vector2 = Vector2(speed * cos(sprite_2d.global_rotation), speed * sin(sprite_2d.global_rotation))
	get_parent().position = get_parent().position + movement
	
func turn_left():
	sprite_2d.rotation_degrees -= 30

func turn_right():
	sprite_2d.rotation_degrees += 30


