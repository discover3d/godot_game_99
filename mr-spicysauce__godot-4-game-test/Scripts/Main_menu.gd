extends Control


func _ready():
	pass 

func _process(delta):
	pass


func _on_test_start_game_pressed():
	get_tree().change_scene_to_file("res://Scenes/start_game_intro.tscn")


func _on_new_game_mouse_entered():
	$MarginContainer/HBoxContainer2/VBoxContainer/New_game/GPUParticles2D.show()

func _on_new_game_mouse_exited():
	$MarginContainer/HBoxContainer2/VBoxContainer/New_game/GPUParticles2D.hide()


func _on_load_game_mouse_entered():
	$MarginContainer/HBoxContainer2/VBoxContainer/Load_game/GPUParticles2D.show()


func _on_load_game_mouse_exited():
	$MarginContainer/HBoxContainer2/VBoxContainer/Load_game/GPUParticles2D.hide()


func _on_options_mouse_entered():
	$MarginContainer/HBoxContainer2/VBoxContainer/Options/GPUParticles2D.show()


func _on_options_mouse_exited():
	$MarginContainer/HBoxContainer2/VBoxContainer/Options/GPUParticles2D.hide()


func _on_test_start_game_mouse_entered():
	$MarginContainer/HBoxContainer2/VBoxContainer/Test_start_game/GPUParticles2D.show()


func _on_test_start_game_mouse_exited():
	$MarginContainer/HBoxContainer2/VBoxContainer/Test_start_game/GPUParticles2D.hide()
