@tool
extends SubViewport

func _process(delta):
	
	$Label.text = "Interact with\n " + get_parent().get_parent().name
	
	size = $Label.size
