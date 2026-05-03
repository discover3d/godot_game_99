extends KinematicBody2D

export (PackedScene) var fire_projectile_scene

signal new_background_point_reached

signal hit

# TODO export variables at design processs
var vertical_speed = 0
var horizontal_speed = 0

var screen_size
var velocity = Vector2()

# Called when the node enters the scene tree for the first time.
func _ready():
	screen_size = get_viewport_rect().size
	turn_off_visibility()
	$AnimatedSprite.animation = "bird_form_fly"
# Called every frame. 'delta' is the elapsed time since the previous frame.

func _physics_process(_delta):

	velocity.x = vertical_speed

	# Vertical movement
	if Input.is_action_pressed("up") and self.global_position.y > 30:
		velocity.y = -horizontal_speed
	elif Input.is_action_pressed("down") and self.global_position.y < 610:
		velocity.y = horizontal_speed
	else:
		velocity.y = 0
	
	velocity = move_and_slide(velocity)

func turn_on_visibility():
	self.visible = true

func turn_off_visibility():
	self.visible = false

func _on_DynamicBackgroundEasy_add_background():
	emit_signal("new_background_point_reached")

func _on_Area2D_body_entered(body):
	if body != self:
		emit_signal('hit')
		turn_off_visibility()

func enable_movement():
	vertical_speed = 200
	horizontal_speed = 300

func disable_movement():
	vertical_speed = 0
	horizontal_speed = 0

func _on_first_death():
	$AnimatedSprite.animation = "phoenix_form_fly"
