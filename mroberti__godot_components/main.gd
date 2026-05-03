extends Node2D

var action_queue = []
@onready var game_object = $GameObject

signal queue_completed

func _ready():
	# Add actions to the queue
	for n in 40:
		action_queue.append(move.bind())
	
	# Run each action in sequence
	for action in action_queue:
		await action.call()
	queue_completed.emit() # Signal out that the action queue is finished running
	
	action_queue.clear() # Clear the queue for the next turn

func move():
	# To-Do: Determine whether or not the player or game object
	# is computer controlled or not. If it IS computer controlled, 
	# then do the "await" stuff below, otherwise, display movement
	# UI for player to move their ship.....
	# ORRRR........we can group all computer players into one queue
	# and move them all at once and THEN the player....
	
	await get_tree().create_timer(0.25).timeout # Tween the movement
	var num = randi_range ( 0,2 )
	if(num==0):
		game_object.get_node("Ship2D/movement_module").move_forward()
	elif(num==1):
		game_object.get_node("Ship2D/movement_module").turn_left()
	elif(num==2):
		game_object.get_node("Ship2D/movement_module").turn_right()

