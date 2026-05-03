@tool
class_name PolygonSpline extends Node2D
@export_group("Target")
@export var target: Polygon2D = null: get = get_target, set = set_target
@export_group("Points")
@export var points:PackedVector2Array = PackedVector2Array(): get = get_points, set = set_points
@export var is_closed:bool = false: get = get_is_closed, set = set_is_closed

var _edit_rest_pose = false #flag to disable moving points when editing the rest pose
var _rest_pose:Array = Array()


const N_SEGMENTS = 10

func _get_configuration_warnings():
	if is_instance_valid(target):
		return ["No target polygon assigned"]
	return [] 

func _create_polyline() -> PackedVector2Array:
	var polyline = PackedVector2Array()
	if(points.size() > 1):
		for point_idx in range(points.size()-1):
			var from = points[point_idx]
			var to = points[point_idx+1]
			var pre = points[point_idx-1] if point_idx > 0 else lerp(from, to, -1.0)
			var post = points[point_idx+2] if point_idx+2 < points.size() else lerp(from, to, 2.0)
			var previous_point = from
			if(point_idx == 0 and is_closed):
				pre = points[-1] 

			if(point_idx == points.size()-2 and is_closed):
				post = points[0] 
			
			for step in range(0,N_SEGMENTS+1):
				var t = step * (1.0/N_SEGMENTS)
				var next_point = from.cubic_interpolate(to, pre, post, t)
				polyline.append(next_point)
				previous_point = next_point
	if(is_closed):
		var from = points[-1]
		var to = points[0]
		var pre = points[-2] 
		var post = points[1]
		var previous_point = from

		var steps = 10
		for step in range(0,steps+1):
			var t = step * (1.0/steps)
			var next_point = from.cubic_interpolate(to, pre, post, t)
			polyline.append(next_point)
			previous_point = next_point

	return polyline

func is_point_on_left_side(point: Vector2, segment_start: Vector2, segment_end: Vector2) -> bool:
	var vector_ap: Vector2 = point - segment_start
	var vector_ab: Vector2 = segment_end - segment_start
	var cross_product: float = vector_ap.cross(vector_ab)
	return cross_product > 0

func _create_rest_pose() -> void:
	if not is_instance_valid(target) or points.size() < 2: return
	var polyline = _create_polyline()
	_rest_pose.clear()
	for vertex in target.polygon:
		var min_distance = 1.79769e308 
		var attachement_idx = 0
		for idx in range(polyline.size() -1):
			var closest_point = Geometry2D.get_closest_point_to_segment(vertex, polyline[idx], polyline[idx+1])
			var distance = closest_point.distance_squared_to(vertex)
			if  distance < min_distance:
				attachement_idx = idx
				min_distance = distance
		
		var segment_start = polyline[attachement_idx]
		var segment_end = polyline[attachement_idx+1]

		var normal_intersection = Geometry2D.get_closest_point_to_segment_uncapped(vertex, segment_start, segment_end)
		var normal = vertex - normal_intersection
		var distance = normal.length()
		if is_point_on_left_side(vertex, segment_start, segment_end): distance *= -1
		var segment = segment_end - segment_start
		var t = (vertex-segment_start).dot(segment)/ segment.length_squared()
		_rest_pose.append({"t": t, "attachement_idx": attachement_idx, "distance": distance})

func _move_points() -> void:
	if not is_instance_valid(target): return
	var polyline = _create_polyline()
	for idx in range(target.polygon.size()):
		var attachement = _rest_pose[idx]

		var attachement_idx = attachement["attachement_idx"]
		var line_start = polyline[attachement_idx]
		var line_end = polyline[attachement_idx+1]

		var line_direction = line_end - line_start
		var normal_intersection = line_start + (line_direction * attachement["t"])
		var normal = Vector2(-line_direction.y, line_direction.x).normalized()

		var new_point = normal_intersection + normal * attachement["distance"]
		target.polygon[idx] = new_point

#properties 
func get_target() -> Polygon2D:
	return target
func set_target(new_target: Polygon2D):
	target = new_target
	if is_instance_valid(target):
		if target.is_node_ready():
			pass
		else:
			pass

func get_points() -> PackedVector2Array:
	return points
func set_points(val: PackedVector2Array):
	points = val
	if is_instance_valid(target):
		if target.is_node_ready():
			if _edit_rest_pose:
				_create_rest_pose()
			else:
				_move_points()
			pass
		else:
			pass

func get_is_closed() -> bool:
	return is_closed

func set_is_closed(val: bool):
	is_closed = val
	_create_rest_pose()
