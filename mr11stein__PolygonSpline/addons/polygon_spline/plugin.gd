@tool
class_name MeshDeformerPlugin extends EditorPlugin

enum SplineEditMode { CREATE, EDIT, DELETE }
var _editor_mode = SplineEditMode.CREATE
var polygon_spline:PolygonSpline
var edited_point_idx = -1
var wip_active = false

var _container = HBoxContainer.new()
var _button_create:Button = Button.new()
var _button_edit:Button = Button.new()
var _button_delete:Button = Button.new()
var _checkbox_edit_rest_pose:Button = CheckBox.new()

const COLOR_SPLINE = Color(0.2,0.8,0.2, 1.0)
const COLOR_SPLINE_HANDLE = Color(0.0,0.8,0.0, 1.0)
const COLOR_SPLINE_HANDLE_SELECTED = Color(1.0,0.2,0.0, 1.0)
const COLOR_POLYGON = Color(0.7,0.7,0.7, 1.0)
const COLOR_POLYGON_VERTEX = Color(0.5,0.5,0.5, 1.0)

func _make_visible(visible):
	_container.visible = visible
	pass

func _edit(object) -> void:
	polygon_spline = object
	if is_instance_valid(polygon_spline) and polygon_spline.points.size() > 1:
		_change_mode(SplineEditMode.EDIT)
	else:
		_change_mode(SplineEditMode.CREATE)
	_checkbox_edit_rest_pose.button_pressed = polygon_spline._edit_rest_pose
	update_overlays()

func _handles(object) -> bool:
	return object is PolygonSpline

func _process(_delta) -> void:
	update_overlays()

func _change_mode(mode: SplineEditMode):
	_button_create.set_pressed_no_signal(false)
	_button_edit.set_pressed_no_signal(false)
	_button_delete.set_pressed_no_signal(false)
	if mode == SplineEditMode.CREATE:
		_button_create.set_pressed_no_signal(true)
	if mode == SplineEditMode.EDIT:
		_button_edit.set_pressed_no_signal(true)
		_end_wip_spline_point()
	if mode == SplineEditMode.DELETE:
		_button_delete.set_pressed_no_signal(true)
		_end_wip_spline_point()
	_editor_mode = mode
	pass

func _notification(what):
	if NOTIFICATION_APPLICATION_FOCUS_OUT == what:
		if wip_active: _end_wip_spline_point()
		pass
	if NOTIFICATION_ENTER_TREE == what:
		add_custom_type("PolygonSpline", "Node2D", preload("Nodes/PolygonSpline.gd"), preload("Nodes/PolygonSpline.svg"))
		_container = HBoxContainer.new()
		_container.visible = false
		add_control_to_container(CONTAINER_CANVAS_EDITOR_MENU, _container)

		_button_create.pressed.connect(func (): _change_mode(SplineEditMode.CREATE))
		_button_create.toggle_mode = true
		_button_create.theme_type_variation = "FlatButton"
		_button_create.icon = get_editor_interface().get_base_control().get_theme_icon("CurveCreate", "EditorIcons")
		_container.add_child(_button_create)

		_button_edit.pressed.connect(func (): _change_mode(SplineEditMode.EDIT))
		_button_edit.toggle_mode = true
		_button_edit.theme_type_variation = "FlatButton"
		_button_edit.icon = get_editor_interface().get_base_control().get_theme_icon("CurveEdit", "EditorIcons")
		_container.add_child(_button_edit)

		_button_delete.pressed.connect(func (): _change_mode(SplineEditMode.DELETE))
		_button_delete.toggle_mode = true
		_button_delete.theme_type_variation = "FlatButton"
		_button_delete.icon = get_editor_interface().get_base_control().get_theme_icon("CurveDelete", "EditorIcons")
		_container.add_child(_button_delete)

		_checkbox_edit_rest_pose.text = "Edit rest pose"
		_checkbox_edit_rest_pose.toggled.connect(_edit_rest_pose)
		_container.add_child(_checkbox_edit_rest_pose)


		#_button_create.connect("pressed", generate_mesh);
	if NOTIFICATION_EXIT_TREE == what:
		_button_create.queue_free()
		_button_edit.queue_free()
		_button_delete.queue_free()


func _forward_canvas_gui_input(event):
	if not is_instance_valid(polygon_spline.target):
		return false

	var mouse = polygon_spline.target.get_local_mouse_position()
	var tolerance = get_editor_interface().get_editor_settings().get("editors/polygon_editor/point_grab_radius")

	if _editor_mode == SplineEditMode.EDIT :
		if event is InputEventMouseButton:
			if not wip_active and event.button_index == MOUSE_BUTTON_LEFT and event.is_pressed():
				var spline_point_idx = 0
				for point in polygon_spline.points:
					if(mouse.distance_to(point) <= tolerance):
						_start_wip_spline_point(spline_point_idx)	
						return true
					spline_point_idx+=1

				return true

			if wip_active and event.button_index == MOUSE_BUTTON_LEFT and not event.is_pressed():
				_end_wip_spline_point()

		if event is InputEventMouseMotion:
			if _editor_mode == SplineEditMode.EDIT and wip_active :
				_move_wip_spline_point(mouse)
				return true


	if _editor_mode == SplineEditMode.CREATE :
		if event is InputEventMouseButton and event.button_index == MOUSE_BUTTON_LEFT and event.is_pressed():
			if polygon_spline.points.size() > 2 and mouse.distance_to(polygon_spline.points[0]) <= tolerance and not polygon_spline.is_closed:
				get_undo_redo().create_action("Spline closed")
				get_undo_redo().add_undo_property(polygon_spline, "is_closed", false)
				polygon_spline.is_closed = true
				return true

			var polyline = polygon_spline._create_polyline()
			for idx in range(polyline.size()-1):
				var closest_point = Geometry2D.get_closest_point_to_segment(mouse, polyline[idx], polyline[idx+1])
				if  mouse.distance_to(closest_point) <= tolerance :
					polygon_spline.points.insert(idx/polygon_spline.N_SEGMENTS+1, mouse)
					polygon_spline._create_rest_pose()
					return true


			polygon_spline.points.append(mouse)
			polygon_spline._create_rest_pose()
			return true

	if _editor_mode == SplineEditMode.DELETE :
		if event is InputEventMouseButton and event.button_index == MOUSE_BUTTON_LEFT and event.is_pressed():
			var spline_point_idx = 0
			for point in polygon_spline.points:
				if(mouse.distance_to(point) <= tolerance):
					polygon_spline.points.remove_at(spline_point_idx)
					polygon_spline._create_rest_pose()
					return true
				spline_point_idx+=1
	
	return false

func _start_wip_spline_point(index_of_edited_point: int):
	wip_active = true
	edited_point_idx = index_of_edited_point
	get_undo_redo().create_action("Spline points changed")
	var undo_copy = polygon_spline.points.duplicate()
	get_undo_redo().add_undo_property(polygon_spline, "points", undo_copy)
	var edit_copy = polygon_spline.points.duplicate()
	polygon_spline.set_points(edit_copy)

func _move_wip_spline_point(new_position: Vector2):
	polygon_spline.points[edited_point_idx] = new_position


func _end_wip_spline_point():
	get_undo_redo().add_do_property(polygon_spline, "points", polygon_spline.points.duplicate())
	get_undo_redo().add_do_property(polygon_spline, "_edit_rest_pose", _checkbox_edit_rest_pose.button_pressed)
	get_undo_redo().commit_action()
	polygon_spline.notify_property_list_changed()
	wip_active = false

func _edit_rest_pose(edit: bool) -> void:
	polygon_spline._edit_rest_pose = edit


func _draw_polygon(overlay: Control) ->void:
	var xform =   polygon_spline.target.get_viewport_transform() * polygon_spline.target.get_global_transform() 
	if(polygon_spline.target.polygons.is_empty()):
		for vertex_idx in range(polygon_spline.target.polygon.size() -1):
			overlay.draw_line(xform*polygon_spline.target.polygon[vertex_idx], xform*polygon_spline.target.polygon[vertex_idx+1], COLOR_POLYGON, -1.0, true)
		for vertex in polygon_spline.target.polygon:
			overlay.draw_circle(xform * vertex, 2, COLOR_POLYGON_VERTEX)
	else:
		for polygon in polygon_spline.target.polygons:
			for idx in range(polygon.size()-1):
				var from_idx = polygon[idx]
				var to_idx = polygon[idx+1]
				overlay.draw_line(xform*polygon_spline.target.polygon[from_idx], xform*polygon_spline.target.polygon[to_idx], COLOR_POLYGON, -1.0, true)
			for vertex_idx in polygon:
				overlay.draw_circle(xform * polygon_spline.target.polygon[vertex_idx], 4, COLOR_POLYGON_VERTEX)

func _draw_polygon_spline(overlay: Control) ->void:
	var xform =   polygon_spline.target.get_viewport_transform() * polygon_spline.target.get_global_transform() 
	var polyline = polygon_spline._create_polyline()
	for idx in range(polyline.size() -1):
		overlay.draw_line(xform*polyline[idx], xform*polyline[idx+1], COLOR_SPLINE, 1.0, true)
	for point in polygon_spline.points:
		overlay.draw_circle(xform * point, 8, COLOR_SPLINE_HANDLE)

	if(wip_active):
		overlay.draw_circle(xform * polygon_spline.points[edited_point_idx], 10, COLOR_SPLINE_HANDLE_SELECTED)


func _forward_canvas_draw_over_viewport(overlay: Control):
	if not is_instance_valid(polygon_spline.target):
		return
	_draw_polygon(overlay)
	_draw_polygon_spline(overlay)