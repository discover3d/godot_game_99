extends Node2D

var rotation_angle = 1
var angle_from = 0
var angle_to = 0

# Called when the node enters the scene tree for the first time.
func _ready():
	pass # Replace with function body.


# Called every frame. 'delta' is the elapsed time since the previous frame.
func _process(delta):
	#angle_from += rotation_angle * delta
	angle_to += rotation_angle * delta

	# We only wrap angles when both of them are bigger than 360.
	if angle_to > 360:
		angle_from = wrapf(angle_from, 0, 360)
		angle_to = wrapf(angle_to, 0, 360)
	queue_redraw()

func _draw():
	var center = Vector2(200, 200)
	var radius = 80
	var color = Color(1.0, 0.0, 0.0)

	draw_circle_arc_poly( center, radius, angle_from, angle_to, color )

func draw_circle_arc(center, radius, angle_from, angle_to, color):
	var nb_points = 32
	var points_arc = PackedVector2Array()

	for i in range(nb_points + 1):
		var angle_point = deg_to_rad(angle_from + i * (angle_to-angle_from) / nb_points - 90)
		points_arc.push_back(center + Vector2(cos(angle_point), sin(angle_point)) * radius)

	for index_point in range(nb_points):
		draw_line(points_arc[index_point], points_arc[index_point + 1], color)

func draw_circle_arc_poly(center, radius, angle_from, angle_to, color):
	var nb_points = 32
	var points_arc = PackedVector2Array()
	points_arc.push_back(center)
	var colors = PackedColorArray([Color.AQUA])

	for i in range(nb_points + 1):
		var angle_point = deg_to_rad(angle_from + i * (angle_to - angle_from) / nb_points - 90)
		points_arc.push_back(center + Vector2(cos(angle_point), sin(angle_point)) * radius)

	draw_polygon(points_arc, colors)
	draw_circle ( center, radius/1.25, Color.BLACK )


func _on_mouse_over_object_mouse_entered():
	pass # Replace with function body.
