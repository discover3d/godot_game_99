extends Node2D

signal first_death

export(PackedScene) var easy_background_scene
export(PackedScene) var arrow_projectile_scene
export(PackedScene) var branch_projectile_scene
export(PackedScene) var stone_projectile_scene
export(PackedScene) var fire_projectile_scene
export(PackedScene) var killer_branch_scene

var scene_count = 1
var death_count = 0
var is_phoenix = false
var is_alive = false
var handle_first_death_in_progress = false
var guarantee_kill = false
var projectile_rand_range_start = 256
var projectile_rand_range_end = 384
var projectile_type_count = 1
var concurrent_projectile_count = 1
var projectile_speed_lower_bound = 150.0
var projectile_speed_higher_bound = 250.0
var game_ended = false
onready var projectile_array = [arrow_projectile_scene,branch_projectile_scene,stone_projectile_scene]

func new_game():
	$HUD.show_message("""
	You leave your nest
	to find some food
	"""
	)
	yield(get_tree().create_timer(5), "timeout")
	$HUD.show_message("""
	But when you return
	you realized your
	eggs has been stolen
	"""
	)
	yield(get_tree().create_timer(5), "timeout")
	$HUD.show_message("""
	You fly into the forest
	to find your eggs!!
	"""
	)
	yield(get_tree().create_timer(5), "timeout")
	$HUD.hide_message()
	$ProjectileTimer.start()
	$Bird.turn_on_visibility()
	$Bird.enable_movement()

func fire_projectiles():
	for _i in range(0,concurrent_projectile_count):
		var selected_index = randi() % projectile_type_count
		var projectile = projectile_array[selected_index].instance()

		if guarantee_kill:
			projectile = killer_branch_scene.instance()

		var projectile_spawn_location = get_node("Bird/ProjectileSpawnPath/ProjectileSpawnLocations")
		projectile_spawn_location.offset = rand_range(projectile_rand_range_start,projectile_rand_range_end)
		var direction = projectile_spawn_location.rotation + PI / 2
		projectile.position = projectile_spawn_location.global_position
		
		if guarantee_kill:
			projectile.position = Vector2($Bird.global_position.x + 960.0,320.0)
			guarantee_kill = false

		projectile.rotation = direction
		var velocity = Vector2(rand_range(projectile_speed_lower_bound, projectile_speed_higher_bound), 0.0)
		projectile.linear_velocity = velocity.rotated(direction)
		add_child(projectile)

func fire_phoenix_projectile():
	var fire_projectile = fire_projectile_scene.instance()
	fire_projectile.position = $Bird.global_position
	fire_projectile.position.y -=20
	fire_projectile.position.x +=50
	var fire_projectile_velocity = Vector2(500.0, 0.0)
	fire_projectile.linear_velocity = fire_projectile_velocity
	add_child(fire_projectile)
	$FireProjectileTimer.stop()

# Called when the node enters the scene tree for the first time.
func _ready():
	randomize()

func _process(_delta):
	if Input.is_action_pressed("fire") and is_phoenix and is_alive and !game_ended:
		$FireProjectileTimer.start()

func handle_level_difficulty():
	if scene_count >= 110:
		end_game()
		game_ended = true
	elif scene_count >= 100:
		$ProjectileTimer.stop()
	elif  scene_count >= 70:
		projectile_rand_range_start = 160
		projectile_rand_range_end = 480
		concurrent_projectile_count = 5
	elif scene_count >= 60:
		projectile_type_count = 3
	elif scene_count >= 40:
		projectile_rand_range_start = 192
		projectile_rand_range_end = 448
		concurrent_projectile_count = 4
	elif scene_count >= 25 and is_phoenix:
		projectile_rand_range_start = 224
		projectile_rand_range_end = 416
		concurrent_projectile_count = 3
	elif scene_count >= 20 and !is_phoenix:
		concurrent_projectile_count = 1
		guarantee_kill = true
	elif scene_count >= 15:
		projectile_speed_lower_bound = 100.0
		projectile_speed_higher_bound = 300.0
	elif scene_count >= 10:
		concurrent_projectile_count = 2
	elif scene_count >= 5:
		projectile_type_count = 2

func _on_Bird_new_background_point_reached():
	var background_scene = easy_background_scene.instance()
	background_scene.connect("add_background",self,"_on_Bird_new_background_point_reached")
	background_scene.set_position(Vector2(1920.0 * scene_count, 0.0))
	add_child(background_scene)
	move_child(background_scene, 0)
	if !game_ended:
		scene_count += 1
	handle_level_difficulty()

func _on_ProjectileTimer_timeout():
	fire_projectiles()

func revive():
	$Bird.turn_on_visibility()
	$Bird.enable_movement()
	$ProjectileTimer.start()
	is_phoenix = true
	is_alive = true

func handle_first_death():
	handle_first_death_in_progress = true
	$HUD.show_message('YOU DIED')
	yield(get_tree().create_timer(3), "timeout")
	$HUD.show_message('BUT\nDEATH IS ONLY\nTHE BEGINNING\nFOR YOU')
	yield(get_tree().create_timer(3), "timeout")
	$HUD.show_message('PHOENIX!!')
	yield(get_tree().create_timer(3), "timeout")
	$HUD.show_message('You can press \nspace button\nto fire projectiles')
	yield(get_tree().create_timer(5), "timeout")
	$HUD.hide_message()
	emit_signal("first_death")
	revive()
	handle_first_death_in_progress = false

func handle_death():
	is_alive = false
	death_count +=1
	if death_count == 1:
		handle_first_death()
	elif !handle_first_death_in_progress:
		$HUD.show_message('Reviving...')
		yield(get_tree().create_timer(3), "timeout")
		$HUD.hide_message()
		revive()

func _on_Bird_hit():
	$ProjectileTimer.stop()
	$Bird.disable_movement()
	get_tree().call_group("projectiles", "queue_free")
	handle_death()

func end_game():
	$ProjectileTimer.stop()
	$Bird.disable_movement()
	get_tree().call_group("projectiles", "queue_free")
	$Bird.turn_off_visibility()
	$HUD.show_message("""
	You found your
	stolen eggs at a
	different birds nest
	"""
	)
	yield(get_tree().create_timer(5), "timeout")
	$HUD.show_message("""
	You make other bird
	run away and
	keep your eggs
	until they hatched
	"""
	)
	yield(get_tree().create_timer(5), "timeout")
	$HUD.show_message("""
	Happy End !!
	"""
	)
	yield(get_tree().create_timer(5), "timeout")
	$HUD.show_message("""
	Thanks for playing!!
	"""
	)
