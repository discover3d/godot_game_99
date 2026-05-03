extends Node3D

var player_looking
var is_on = false

func _on_sink_area_entered(area):
	if area.name == "PlayerRay":
		$"3D_Text".show()
		player_looking = true

func _on_sink_area_exited(area):
	if area.name == "PlayerRay":
		$"3D_Text".hide()
		player_looking = false

func _input(event):
	if player_looking == true and Input.is_action_just_pressed("Interact"):
		if is_on:
			$AudioStreamPlayer3D.stop()
			$GPUParticles3D.emitting = false
			is_on = false
		else:
			$AudioStreamPlayer3D.play()
			$GPUParticles3D.emitting = true
			is_on = true
