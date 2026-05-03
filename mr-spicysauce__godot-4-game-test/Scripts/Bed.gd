extends MeshInstance3D

func _on_area_3d_area_entered(area):
	if area.name == "PlayerRay":
		$"3D_Text".show()


func _on_area_3d_area_exited(area):
	if area.name == "PlayerRay":
		$"3D_Text".hide()
