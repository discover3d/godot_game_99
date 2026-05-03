@tool
@icon("res://addons/ECS/Component/icon.png")
class_name Component extends Entity

var þ:Entity:
	get(): return get_parent()

func get_actions() -> Dictionary[String, Variant]: return {}

func __(component: Variant): return get_parent().___(component)

func _get_configuration_requirements(): return []

func _get_configuration_warnings():
	var p = get_parent()
	if not p or (p and not p is Entity) or (p and p is Component): return ["[Component] nodes are only valid as children of [Entity] nodes."]
	var warnings = []
	var reqs = _get_configuration_requirements()
	for req in reqs:
		var found = false
		for c in p.get_children():
			if is_instance_of(c, req):
				found = true
				break
		if found == false:
			warnings.append("Parent [Entity] missing required ["+str(req)+"] component.")
	return warnings
