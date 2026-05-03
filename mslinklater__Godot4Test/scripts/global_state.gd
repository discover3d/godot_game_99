extends Node

var debugMode : bool

func _ready():
	debugMode = false

func _process(delta):
	if Input.is_action_just_pressed("DebugToggle"):
		GlobalState.debugMode = !GlobalState.debugMode
		
