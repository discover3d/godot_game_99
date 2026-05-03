extends Area3D

var look_at_object
var object_name

func _on_area_entered(area):
	look_at_object = true
	object_name = area.name
	print(area.name)

func _on_area_exited(area):
	look_at_object = false
	object_name = ""
	$"../../GUI/On_screen_text/Label".text = ""

func _physics_process(delta):
	if Input.is_action_just_pressed("Interact"):
		if object_name == "Bad_chinese_box":
			$"../../GUI/On_screen_text/Label".text = "\nThis is a poorly made chinese_Take_away_Box!\n This would recover a players health...\n You are a NPC. You can not eat."
		if object_name == "Wardrobe":
			$"../../GUI/On_screen_text/Label".text ="\n If you where a player you could\n get the clothing DLC"
		if object_name == "Bed":
			$"../../GUI/On_screen_text/Label".text ="\n If you where a player this is where\n you set your spawn"
			
