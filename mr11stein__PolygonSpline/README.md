# PolygonSpline
A Godot plugin to deform Polygon2D nodes using a spline

## How it works
The spline gets discretized into a polyline. 
Then for each vertex in the Polygon2D, the PolygonSpline searches its closest polyline segment and calculates the normal to the line (including outside the segment) and the scalar of the point on the line (including outside the segment) 
The PolygonSpline then stores the distance from the vertex to the line including a sign for the handedness. If the spline is modified, it calculate the new position of the vertex by offsetting the vertex by the same normal at the same scalar.

![Alt text](/screenshot.jpg?raw=true "Example for the PolygonSpline")
