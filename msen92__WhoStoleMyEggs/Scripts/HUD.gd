extends CanvasLayer

signal start_game

# Called when the node enters the scene tree for the first time.
func _ready():
	$ReviveCount.hide()

func show_message(text):
	$Message.text = text
	$Message.show()

func hide_message():
	$Message.hide()

func update_review_counter(count):
	$ReviveCount.text = 'Revive count: ' + str(count)

func _on_Button_pressed():
	emit_signal('start_game')
	$StartButton.hide()
	$GameTitle.hide()
