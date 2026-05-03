@tool
@icon("res://addons/ECS/Entity/icon.png")
class_name Entity extends Node3D
@export var sleep: bool = false

var valid_actions: Dictionary = {}

func _ready() -> void:
	child_entered_tree.connect(_on_child_entered_tree)
	child_order_changed.connect(_on_child_order_changed)
	_update_actions()

func _on_child_entered_tree(child: Node):
	set_editable_instance(child, true)
	update_configuration_warnings()

func _on_child_order_changed():
	_update_actions()

func _update_actions():
	valid_actions = {}
	for c in get_children():
		if c is Component:
			var actions = c.get_actions()
			if not actions.is_empty():
				print(valid_actions)
				print(actions)
				valid_actions.merge(actions)

func ___(property: Variant) -> Component: return get_first_child_of_type(property)

func get_first_child_of_type(property: Variant) -> Component:
	for c in get_children():
		if is_instance_of(c, property):
			return c
	return null
