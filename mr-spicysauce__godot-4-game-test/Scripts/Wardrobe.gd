extends MeshInstance3D

func _on_wardrobe_area_entered(area):
	if area.name == "PlayerRay":
		$"3D_Text".show()
		print("test")

func _on_wardrobe_area_exited(area):
	if area.name == "PlayerRay":
		$"3D_Text".hide()
